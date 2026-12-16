using UnityEngine;
public sealed class KartSceneBuilder : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Build(){ if(FindFirstObjectByType<KartController>())return;
 var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.name="Трасса — покрытие";ground.transform.position=new Vector3(0,-.25f,0);ground.transform.localScale=new Vector3(100,.5f,100);
 var kart=new GameObject("Karting");kart.transform.position=new Vector3(0,.15f,0);var rb=kart.AddComponent<Rigidbody>();rb.mass=220;rb.centerOfMass=new Vector3(0,-.3f,0);rb.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;var col=kart.AddComponent<BoxCollider>();col.size=new Vector3(1.3f,.25f,2);col.material=new PhysicsMaterial("No Friction"){dynamicFriction=0,staticFriction=0,bounciness=0,frictionCombine=PhysicsMaterialCombine.Minimum};kart.AddComponent<KartEngine>();var ctl=kart.AddComponent<KartController>();
 var body=GameObject.CreatePrimitive(PrimitiveType.Cube);body.name="Кузов";body.transform.SetParent(kart.transform,false);body.transform.localScale=new Vector3(1.3f,.25f,2);body.transform.localPosition=new Vector3(0,.2f,0);Destroy(body.GetComponent<Collider>());
 Transform[] ws=new Transform[4];Vector3[] p={new(-.7f,-.05f,.68f),new(.7f,-.05f,.68f),new(-.7f,-.05f,-.68f),new(.7f,-.05f,-.68f)};for(int i=0;i<4;i++){var w=GameObject.CreatePrimitive(PrimitiveType.Cylinder);w.name=new[]{"FL","FR","RL","RR"}[i];w.transform.SetParent(kart.transform,false);w.transform.localPosition=p[i];w.transform.localRotation=Quaternion.Euler(0,0,90);w.transform.localScale=new Vector3(.28f,.12f,.28f);Destroy(w.GetComponent<Collider>());ws[i]=w.transform;}
 ctl.SetWheels(ws);
 var cam=Camera.main;if(!cam){var c=new GameObject("Main Camera");cam=c.AddComponent<Camera>();c.tag="MainCamera";}var follow=cam.gameObject.AddComponent<KartCamera>();follow.SetTarget(kart.transform);cam.transform.position=kart.transform.position+new Vector3(0,4,-7);cam.transform.LookAt(kart.transform.position+Vector3.up*.7f);
 var light=FindFirstObjectByType<Light>();if(!light){var l=new GameObject("Directional Light");light=l.AddComponent<Light>();light.type=LightType.Directional;l.transform.rotation=Quaternion.Euler(50,-30,0);}
 }
}


