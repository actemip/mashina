using UnityEngine;
public sealed class KartCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset=new Vector3(0,4.2f,-7.5f);
    [SerializeField] float followSpeed=6f, lookHeight=0.7f;
    public void SetTarget(Transform value){target=value;}
    void LateUpdate(){if(!target)return;Vector3 desired=target.position+target.TransformDirection(offset);transform.position=Vector3.Lerp(transform.position,desired,1-Mathf.Exp(-followSpeed*Time.deltaTime));Vector3 look=target.position+Vector3.up*lookHeight;Quaternion rotation=Quaternion.LookRotation(look-transform.position,Vector3.up);transform.rotation=Quaternion.Slerp(transform.rotation,rotation,1-Mathf.Exp(-followSpeed*Time.deltaTime));}
}
