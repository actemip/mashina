using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public sealed class KartEngine : MonoBehaviour
{
 [SerializeField] AnimationCurve torqueCurve=new AnimationCurve(new Keyframe(800,28),new Keyframe(3000,42),new Keyframe(5200,30),new Keyframe(6000,0));
 [SerializeField] float maxRpm=6000,inertia=.22f,frictionTorque=5,finalDrive=7.5f,wheelRadius=.28f;
 public float Rpm{get;private set;}=800; public float Torque{get;private set;} float throttle;
 public void Step(float input,float wheelRpm,float dt){throttle=Mathf.MoveTowards(throttle,input,dt*2.5f);float coupled=Mathf.Abs(wheelRpm)*finalDrive;float engineTorque=torqueCurve.Evaluate(Rpm)*throttle;float target=Mathf.Clamp(Rpm+(engineTorque-frictionTorque)/inertia*dt*9.55f,800,maxRpm);Rpm=Mathf.Min(maxRpm,Mathf.Max(coupled,target));Torque=torqueCurve.Evaluate(Rpm)*throttle;}
 public float DriveForce=>Torque*finalDrive/wheelRadius;
}
