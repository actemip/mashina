using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(KartEngine))]
public sealed class KartController : MonoBehaviour
{
    [SerializeField] Transform[] wheels = new Transform[4];
    [Header("Шины и шасси")][SerializeField] float mass=220, frontShare=.45f, mu=1.25f, frontCornering=1800, rearCornering=1500, rolling=35, maxSteerAngle=28, brakeForce=1800;
    Rigidbody rb; KartEngine engine; InputAction move, handbrake; float steer, throttle; bool hand;
    float frontFy, rearFx; readonly float[] lateral=new float[4];
    public void SetWheels(Transform[] value){wheels=value;}
    void Awake(){rb=GetComponent<Rigidbody>();engine=GetComponent<KartEngine>();rb.mass=mass;rb.centerOfMass=new Vector3(0,-.35f,0);rb.linearDamping=0;
      move=new InputAction("Move",InputActionType.Value,expectedControlType:"Vector2");move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s").With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");move.AddBinding("<Gamepad>/leftStick");
      handbrake=new InputAction("Handbrake",InputActionType.Button);handbrake.AddBinding("<Keyboard>/space");handbrake.AddBinding("<Gamepad>/buttonSouth");}
    void OnEnable(){move.Enable();handbrake.Enable();} void OnDisable(){move.Disable();handbrake.Disable();}
    void FixedUpdate(){Vector2 input=move.ReadValue<Vector2>();steer=input.x;throttle=input.y;hand=handbrake.IsPressed();float speed=rb.linearVelocity.magnitude;float wheelRpm=speed/(2*Mathf.PI*.28f)*60;engine.Step(Mathf.Max(0,throttle),wheelRpm,Time.fixedDeltaTime);frontFy=rearFx=0;
      for(int i=0;i<4;i++){if(wheels==null||wheels.Length<=i||!wheels[i])continue;bool front=i<2;Vector3 fwd=front?Quaternion.AngleAxis(steer*maxSteerAngle,transform.up)*transform.forward:transform.forward;Vector3 right=Vector3.Cross(transform.up,fwd);Vector3 v=rb.GetPointVelocity(wheels[i].position);float vl=Vector3.Dot(v,fwd),vt=Vector3.Dot(v,right);lateral[i]=vt;
        float n=mass*Physics.gravity.magnitude*(front?frontShare/2:(1-frontShare)/2);float fx=0;
        if(front){float brake=throttle<-.05f?brakeForce/2:0;fx=Mathf.Clamp(-rolling*Mathf.Sign(vl)-brake*Mathf.Sign(vl),-mu*n,mu*n);}else{float drive=engine.DriveForce*.5f;float brake=throttle<-.05f?brakeForce/2:0;fx=Mathf.Clamp(drive-rolling*Mathf.Sign(vl)-brake*Mathf.Sign(vl),-mu*n,mu*n);}
        float fy=(!front&&hand)?0:Mathf.Clamp(-(front?frontCornering:rearCornering)*vt,-mu*n,mu*n);float cap=Mathf.Sqrt(Mathf.Max(0,mu*mu*n*n-fx*fx));fy=Mathf.Clamp(fy,-cap,cap);if(front)frontFy+=fy;else rearFx+=fx;rb.AddForceAtPosition(fwd*fx+right*fy,wheels[i].position);}
      if(throttle<-.05f&&speed<.15f)rb.linearVelocity=Vector3.zero;
      if(wheels!=null)for(int i=0;i<Mathf.Min(2,wheels.Length);i++)if(wheels[i])wheels[i].localRotation=Quaternion.Euler(0,steer*maxSteerAngle,90);
    }
    void OnGUI(){if(!rb||!engine)return;float speed=rb.linearVelocity.magnitude;GUI.Box(new Rect(12,12,305,205),$"КАРТИНГ — телеметрия\nСкорость: {speed:F1} м/с ({speed*3.6f:F1} км/ч)\nRPM: {engine.Rpm:F0}\nМомент двигателя: {engine.Torque:F1} Н·м\nFx задней оси: {rearFx:F0} Н\nFy передней оси: {frontFy:F0} Н\nv_lat задних колёс: {lateral[2]:F2}, {lateral[3]:F2} м/с\nW/S — газ/тормоз, A/D — руль, Space — ручник");}
}
