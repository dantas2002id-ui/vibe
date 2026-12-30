using UnityEngine;
[RequireComponent(typeof(Animator))]
public class LabMotion : MonoBehaviour {
    public Transform grip;
    public Camera viewer;
    Animator anim;
    int index=-1;
    float elapsed;
    public int feet,hands;
    public static readonly string[] States={"Idle","Walk","Run","Turn"};
    void Awake(){anim=GetComponent<Animator>();anim.cullingMode=AnimatorCullingMode.AlwaysAnimate;}
    void Update(){
        elapsed+=Time.deltaTime;
        int next=(int)(elapsed/3)%4;
        if(next!=index){
            index=next;
            anim.CrossFadeInFixedTime(States[index],.18f);
            Debug.Log("LAB STATE "+States[index]);
        }
    }
    void OnAnimatorIK(int layer){
        Plant(AvatarIKGoal.LeftFoot,HumanBodyBones.LeftFoot);
        Plant(AvatarIKGoal.RightFoot,HumanBodyBones.RightFoot);
        float w=index==3?Mathf.SmoothStep(0,1,Mathf.Min(elapsed%3,3-elapsed%3)*3):0;
        anim.SetIKPositionWeight(AvatarIKGoal.RightHand,w);
        anim.SetIKPosition(AvatarIKGoal.RightHand,grip.position);
        if(w>.8f) hands++;
    }
    void Plant(AvatarIKGoal goal,HumanBodyBones bone){
        var pos=anim.GetBoneTransform(bone).position;
        if(Physics.Raycast(pos+Vector3.up*.35f,Vector3.down,out var hit,1)){
            float w=1-Mathf.InverseLerp(.11f,.23f,pos.y-hit.point.y);
            anim.SetIKPositionWeight(goal,w);
            anim.SetIKRotationWeight(goal,w*.9f);
            anim.SetIKRotation(goal,Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.forward,hit.normal),hit.normal));
            anim.SetIKPosition(goal,hit.point+Vector3.up*.095f);
            feet++;
        }
    }
    void LateUpdate(){
        var p=transform.position+Vector3.up*.86f;
        viewer.transform.position=p+Quaternion.Euler(0,25*Mathf.Sin(elapsed*.55f),0)*new Vector3(.45f,.34f,3.05f);
        viewer.transform.LookAt(p);
    }
}


