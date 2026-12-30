using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

public partial class FieldMotion:MonoBehaviour {
 public Camera cam;
 public Light sun;
 public Transform blade,enemy;
 public bool inspect;
 public float maxGuardError;
 public GameObject[] armour;
 readonly System.Collections.Generic.List<(SkinnedMeshRenderer mesh,int channel,int axis)> morphs=new();
 public int corrections;
 readonly float[] weights=new float[8];
 float offhand;
 public float secondGap;
 public Animator a;
 public string phase;
 public float elapsed,gripGap;
 public int checks;
 public bool rear;
 float speed,vertical,tilt,pelvis,dy,action,defend,recoil,evade,secondary,turn,reach;
 Vector3 previous,travel;
 int mode=-1;
 readonly Vector3[] plant=new Vector3[2];
 readonly bool[] fixedFoot=new bool[2];
 public static readonly string[] Labels={"Respirar","Andar","Rampa","Subir","Correr","Giro","Voltar","Descer","Sprint","Frear","Lateral","Recuar","Guarda","Defletir","Corte","Impacto","Esquiva","Atordoado","Retomar"};
 static readonly float[] starts={0,3,5,6.5f,8,9,10,11,12.5f,13.8f,15,16,17,18,19,20.3f,21.3f,22.4f,23.6f,25};
 float Pulse(float u,float peak)=>SmoothStep(0,1,u/peak)*SmoothStep(1,0,(u-peak)/(1-peak));
 void Awake(){
  a=GetComponent<Animator>();a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
  previous=transform.position;
  string[] names={"LeftForeArm","RightForeArm","LeftLeg","RightLeg","LeftArm","RightArm"};
  foreach(var mesh in GetComponentsInChildren<SkinnedMeshRenderer>()){
   for(int n=0;n<mesh.sharedMesh.blendShapeCount;n++){
    string name=mesh.sharedMesh.GetBlendShapeName(n);
    int axis=System.Array.FindIndex(names,x=>name.EndsWith(x));
    if(axis>=0)corrections++;
    else axis=mesh.name=="Hair"||mesh.name=="Sash"?6:7;
    morphs.Add((mesh,n,axis));
    Debug.Log($"FIELD MORPH {mesh.name} {name} {axis}");
   }
  }
 }
 void Update(){
  float dt=Time.deltaTime;
  elapsed+=dt;
#if UNITY_EDITOR
  if(freeReview){WalkReview(dt);return;}
  if(route!=null){DuelRoute(dt);return;}
#endif
  float t=elapsed%25;
  int i=0;while(i<18&&t>=starts[i+1])i++;
  float u=InverseLerp(starts[i],starts[i+1],t);
  if(mode!=i){
   mode=i;phase=Labels[i];
   string clip=i==1||i==3||i==7||i==10||i==11?"Walk":i==2||i==4||i==6||i==8?"Run":i==5?"Turn":"Idle";
   int hash=Animator.StringToHash(clip);
   if(a.GetCurrentAnimatorStateInfo(0).shortNameHash!=hash)a.CrossFadeInFixedTime(hash,.14f);
   foreach(var obj in armour)obj.SetActive((int)(elapsed/25)%2==0);
  }
  if(Keyboard.current!=null&&Keyboard.current.cKey.wasPressedThisFrame)rear=!rear;
  enemy.gameObject.SetActive(rear && i>=10);
  if(Keyboard.current!=null&&Keyboard.current.vKey.wasPressedThisFrame)inspect=!inspect;
  float z=t<3?0:t<5?3*u*u*(2-u):t<6.5f?3+3*u:t<8?6+2*u:t<9?8+2.8f*u:t<10?10.8f:t<11?10.8f-2.8f*u:t<12.5f?8-2*u:t<13.8f?6-5*u:t<15?1-(2-u)*u:t<16?0:t<17?-.62f*u:t<19?-.62f:t<20.3f?-.62f+.62f*SmoothStep(0,1,u):0;
  float x=i==10?SmoothStep(0,1,u)*.86f:i==11?.86f:i==12?.86f*SmoothStep(1,0,u):i==16?-1.32f*SmoothStep(0,1,u):i==17?-1.32f:i==18?-1.32f*SmoothStep(1,0,u):0;
  float yaw=t<9?0:t<10?180*SmoothStep(0,1,u):t<13.8f?180:t<15?180+180*SmoothStep(0,1,u):0;
  Vector3 dest=new Vector3(x,0,z);
  if(Physics.Raycast(dest+Vector3.up*3,Vector3.down,out var ground,5,1))dest.y=ground.point.y;
  dest.y=Mathf.SmoothDamp(transform.position.y,dest.y,ref vertical,.055f);
  travel=(dest-previous)/Max(dt,.001f);previous=dest;
  float target=Vector3.ProjectOnPlane(travel,Vector3.up).magnitude;
  tilt=Lerp(tilt,Clamp((target-speed)*5,-9,13),1-Exp(-12*dt));
  speed=Lerp(speed,target,1-Exp(-9*dt));
  transform.SetPositionAndRotation(dest,Quaternion.Euler(0,yaw,0));
  a.speed=i>=1&&i<=8&&i!=5?Clamp(speed/(i==1||i==3||i==7?1.38f:2.8f),.76f,1.43f):1;
  action=i==14?Pulse(u,.29f)-.98f*Pulse(Clamp01((u-.31f)/.69f),.33f):0;
  defend=i==13?Pulse(u,.26f):0;
  recoil=i==15?Pulse(u,.16f):i==17?Pulse(u,.36f)*.82f:0;
  evade=i==16?Pulse(u,.52f):0;
  reach=Lerp(reach,i>=10&&i<=15?1:0,1-Exp(-12*dt));
  secondary=Lerp(secondary,tilt+speed*3+12*recoil,1-Exp(-5*dt));
  turn=Lerp(turn,i==5?sinTurn(u):i==10?-9:0,1-Exp(-11*dt));
  sun.intensity=1.65f+.58f*Cos(t*.64f);
  sun.transform.rotation=Quaternion.Euler(43,140+70*Sin(t*.27f),0);
 }
 float sinTurn(float u)=>19*Sin(u*PI);
 void Offset(HumanBodyBones b,Vector3 angles){
  var bone=a.GetBoneTransform(b);
  if(bone)a.SetBoneLocalRotation(b,bone.localRotation*Quaternion.Euler(angles));
 }
#if UNITY_EDITOR
 public readonly System.Collections.Generic.List<long> ikSamples=new System.Collections.Generic.List<long>(1600);
 void OnAnimatorIK(int layer){
  if(!switchback){SolveIK(layer);return;}
  long start=System.Diagnostics.Stopwatch.GetTimestamp();
  SolveIK(layer);
  ikSamples.Add(System.Diagnostics.Stopwatch.GetTimestamp()-start);
 }
 void SolveIK(int layer){
#else
 void OnAnimatorIK(int layer){
#endif
  float t=elapsed,breath=Sin(t*2.26f)+.24f*Sin(t*3.72f);
  var f=transform.forward;var right=transform.right;
  float lower=0;
  float stride=Clamp01(speed/1.2f);
  float cycle=a.GetCurrentAnimatorStateInfo(0).normalizedTime*2*PI;
  var path=Vector3.ProjectOnPlane(travel,Vector3.up).normalized;
  for(int j=0;j<2;j++){
   var goal=j==0?AvatarIKGoal.LeftFoot:AvatarIKGoal.RightFoot;
   var foot=a.GetBoneTransform(j==0?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);
#if UNITY_EDITOR
   if(plan!=null){
    ApplyPlan(j,goal,foot.position,ref lower);
    continue;
   }
#endif
   Vector3 p=foot.position;
   float arc=cycle+(j==0?0:PI);
   if(speed>.25f && (mode==10||mode==11||mode==16)){
    var lateral=transform.position+right*(j==0?-.14f:.14f)+path*(.21f*Sin(arc));
    p.x=Lerp(p.x,lateral.x,stride);p.z=Lerp(p.z,lateral.z,stride);
   }
   if(!Physics.Raycast(p+Vector3.up*.58f,Vector3.down,out var hit,1.5f,1)){fixedFoot[j]=false;continue;}
   float lift=p.y-transform.position.y-.086f;
   float w=1-InverseLerp(.015f,.16f,lift);
   Vector3 target=hit.point+Vector3.up*.099f;
   // Test the length of the sole, then move a planted boot clear of a riser.
   float edge=0;
   for(int end=0;end<2;end++){
    float extent=end==0?.215f:-.078f;
    var probe=p+extent*f+Vector3.up*.58f;
    if(!Physics.Raycast(probe,Vector3.down,out var tip,1.5f,1))continue;
    float rise=tip.point.y-hit.point.y;
    if(rise<.065f||rise>.19f)continue;
    if(w>.65f){
     float lo=0,hi=1;
     for(int k=0;k<5;k++){
      float mid=(lo+hi)*.5f;
      if(Physics.Raycast(p+f*(extent*mid)+Vector3.up*.58f,Vector3.down,out var edgeHit,1.5f,1)&&edgeHit.point.y>hit.point.y+.055f)hi=mid;
      else lo=mid;
     }
     target-=f*(extent*(1-lo)+Sign(extent)*.012f);
    }else edge=Max(edge,rise);
   }
   target.y+=edge;
   if(w<.6f||Vector3.Distance(target,plant[j])>.235f)fixedFoot[j]=false;
   if(!fixedFoot[j]&&w>.86f){plant[j]=target;fixedFoot[j]=true;}
   if(fixedFoot[j])target=Vector3.Lerp(target,plant[j],w);
   // Recheck the planted point after locking, including small seams between tilted slabs.
   Vector3 tangent=Vector3.ProjectOnPlane(f,hit.normal).normalized;
   Vector3 across=Vector3.Cross(hit.normal,tangent);
   if(w>.6f && transform.position.z>7.65f){
    float correction=-.12f;
    for(int l=0;l<6;l++)for(int side=-1;side<=1;side+=2){
     Vector3 sole=target-hit.normal*.0985f+tangent*(l*.051f-.054f)+across*(side*.043f);
     if(Physics.Raycast(sole+Vector3.up*.31f,Vector3.down,out var slab,.62f,1))
       correction=Max(correction,slab.point.y-sole.y);
    }
    target.y+=Clamp(correction,-.06f,.12f);
   }
   lower=Min(lower,(target.y-p.y)*w);
   float above=Max(0,lift)*.75f+stride*Max(0,Cos(arc))*.036f;
   target.y+=above*(1-w);
   float support=Max(edge>0?1:w,Max(InverseLerp(.02f,.11f,hit.point.y-transform.position.y),mode==10||mode==11||mode==16?stride:0));
   a.SetIKPositionWeight(goal,support);
   a.SetIKPosition(goal,target);
   a.SetIKRotationWeight(goal,w);
   a.SetIKRotation(goal,Quaternion.LookRotation(Vector3.ProjectOnPlane(f,hit.normal),hit.normal));
   checks++;
  }
  pelvis=Mathf.SmoothDamp(pelvis,Clamp(lower,-.16f,.045f),ref dy,.052f);
  Vector3 bodyOffset=Vector3.up*(pelvis+.004f*breath-.09f*recoil-.22f*evade-.04f*reach)+right*(.015f*Sin(t*1.53f)-.08f*evade);
#if UNITY_EDITOR
  if(balanceTrial)bodyOffset=BalanceOffset(bodyOffset);
#endif
  a.bodyPosition+=bodyOffset;
  float lean=0,bank=0;
#if UNITY_EDITOR
  if(balanceTrial){lean=sway.y*120;bank=-sway.x*120;}
#endif
  Offset(HumanBodyBones.Spine,new Vector3(lean+tilt+Min(speed,4)*2.3f+8*reach+31*evade-10*recoil,turn*.42f+action*21,bank+evade*21));
  Offset(HumanBodyBones.Chest,new Vector3(1.5f*breath+25*recoil,action*26+turn*.42f,defend*9));
  Offset(HumanBodyBones.RightShoulder,new Vector3(1.5f*breath,action*9,-3*reach));
  Offset(HumanBodyBones.LeftShoulder,new Vector3(-breath,action*7,2*reach));
  a.SetLookAtWeight(.72f,.09f,.78f,.48f,.56f);
  a.SetLookAtPosition(transform.position+Vector3.up*(1.48f+.035f*breath)+f*2+right*(.16f*Sin(t*.96f)+turn*.025f));
  Vector3 local=Vector3.Lerp(new Vector3(.33f,.87f+.045f*speed,.26f+.036f*speed+.074f*Sin(elapsed*7)*Min(speed,1)),new Vector3(.085f+.185f*action,1.095f+.19f*action+.215f*defend,.435f-.12f*Abs(action)),reach);
  local.y-=evade*.19f+.08f*recoil;
  var grip=transform.TransformPoint(local);
  var orientation=transform.rotation*Quaternion.Euler(41-reach*21+Max(0,-action)*65,action*32,-48+reach*37-58*action+defend*39);
  blade.SetPositionAndRotation(grip,orientation);

  offhand=reach;
  Hand(true,grip,orientation,1);
#if UNITY_EDITOR
  if(balanceTrial){
   var goal=AvatarIKGoal.LeftHand;
   var sample=transform.InverseTransformPoint(Bone(HumanBodyBones.LeftHand).position);
   if(!armReady){armReady=true;armSample=sample;}
   armSample=Vector3.SmoothDamp(armSample,sample,ref armVelocity,.044f,6f,Time.deltaTime);
   Hand(false,grip-orientation*Vector3.up*.114f,orientation,reach);
   a.SetIKPosition(goal,Vector3.Lerp(transform.TransformPoint(armSample),a.GetIKPosition(goal),reach));
   a.SetIKPositionWeight(goal,1);
  }else
#endif
  Hand(false,grip-orientation*Vector3.up*.114f,orientation,reach);
 }
 Transform Bone(HumanBodyBones b)=>a.GetBoneTransform(b);
 void Hand(bool right,Vector3 center,Quaternion q,float w){
  var goal=right?AvatarIKGoal.RightHand:AvatarIKGoal.LeftHand;
  var wrist=Bone(right?HumanBodyBones.RightHand:HumanBodyBones.LeftHand);
  var index=Bone(right?HumanBodyBones.RightIndexProximal:HumanBodyBones.LeftIndexProximal);
  var little=Bone(right?HumanBodyBones.RightLittleProximal:HumanBodyBones.LeftLittleProximal);
  Vector3 knuckles=(index.position+little.position)*.5f-wrist.position;
  Quaternion basis=Quaternion.LookRotation(knuckles,index.position-little.position);
  Vector3 normal=q*Vector3.right*(right?1:-1);
  Quaternion palm=Quaternion.LookRotation(q*Vector3.forward,q*Vector3.up);
  Vector3 offset=normal*.033f-q*Vector3.forward*.079f;
  a.SetIKPositionWeight(goal,w);a.SetIKRotationWeight(goal,w);
  a.SetIKRotation(goal,palm*Quaternion.Inverse(basis)*wrist.rotation);
  a.SetIKPosition(goal,center+offset);
 }
 Vector3 Close(bool right,float weight){
  var first=right?HumanBodyBones.RightIndexProximal:HumanBodyBones.LeftIndexProximal;
  var palm=Bone(right?HumanBodyBones.RightHand:HumanBodyBones.LeftHand);
  var start=Bone(first);
  var end=Bone(first+9);
  var basis=Quaternion.LookRotation((start.position+end.position)*.5f-palm.position,start.position-end.position);
  palm.rotation=Quaternion.Slerp(Quaternion.identity,blade.rotation*Quaternion.Inverse(basis),weight)*palm.rotation;
  var k=(start.position+end.position)*.5f;
  Vector3 center=k-blade.forward*.018f-blade.right*(right?.033f:-.033f);
  if(weight>.001f){
   for(int i=0;i<4;i++){

    Vector3 axis=blade.right*(right?-1:1);

    for(int j=0;j<3;j++){
     var b=Bone(first+i*3+j);
     var next=j==2?b.position+(b.position-b.parent.position):Bone(first+i*3+j+1).position;
     Vector3 dir=j==0?axis+.2f*blade.forward:j==1?-blade.forward+.33f*axis:-axis-.46f*blade.forward;
     b.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(next-b.position,dir),weight)*b.rotation;
    }
   }
   var thumb=Bone(right?HumanBodyBones.RightThumbProximal:HumanBodyBones.LeftThumbProximal);
   var child=Bone(right?HumanBodyBones.RightThumbIntermediate:HumanBodyBones.LeftThumbIntermediate);
   thumb.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(child.position-thumb.position,center+blade.up*.042f-thumb.position),weight*.72f)*thumb.rotation;
  }
  return center;
 }
 void LateUpdate(){
  var anchor=Close(true,1);
  gripGap=Vector3.Distance(anchor,blade.position);
  blade.position=anchor;
  var other=Close(false,offhand);
  secondGap=Vector3.Distance(other,anchor-blade.up*.114f);
  if(offhand>.995f && mode>=12 && mode<=15)maxGuardError=Max(maxGuardError,secondGap);
  float blink=Exp(-Pow((elapsed%3.91f-1.4f)/.068f,2));
  for(int i=0;i<2;i++){
   var shoulder=Bone(i==0?HumanBodyBones.LeftUpperArm:HumanBodyBones.RightUpperArm).position;
   var elbow=Bone(i==0?HumanBodyBones.LeftLowerArm:HumanBodyBones.RightLowerArm).position;
   var hand=Bone(i==0?HumanBodyBones.LeftHand:HumanBodyBones.RightHand).position;
   var hip=Bone(i==0?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg).position;
   var knee=Bone(i==0?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg).position;
   var ankle=Bone(i==0?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot).position;
   weights[i]=Pow(Clamp01(Vector3.Angle(elbow-shoulder,hand-elbow)/105),2);
   weights[i+2]=Pow(Clamp01(Vector3.Angle(knee-hip,ankle-knee)/110),2);
   weights[i+4]=Clamp01(Vector3.Dot((elbow-shoulder).normalized,-Bone(HumanBodyBones.Chest).up));
  }
  weights[6]=Clamp01(.2f+.04f*secondary);weights[7]=blink;
  foreach(var item in morphs)item.mesh.SetBlendShapeWeight(item.channel,weights[item.axis]*100);
  Vector3 center=transform.position;
  var side=transform.right;var f=transform.forward;
#if UNITY_EDITOR
  CacheSoles();
  if(freeReview && !reviewFeet){
   cam.fieldOfView=46;
   cam.transform.position=center+new Vector3(.35f,2.6f,-3.8f);
   cam.transform.LookAt(center+new Vector3(0,.82f,.62f));
   return;
  }
  if(reviewFeet){
   cam.fieldOfView=38;
   cam.transform.position=center+new Vector3(1.58f,1.06f,1.32f);
   cam.transform.LookAt(center+Vector3.up*.46f);
   return;
  }
#endif
  if(inspect){
   cam.fieldOfView=37;
   cam.transform.position=center+f*1.58f-side*.58f+Vector3.up*1.42f;
   cam.transform.LookAt(center+Vector3.up*1.28f);
   return;
  }
  cam.fieldOfView=rear?53:39;
  cam.transform.position=center+(rear?-f*4.15f+Vector3.up*3.05f+side*1.48f:(mode==3||mode==7?f*.18f+Vector3.up*1.26f+side*3.29f:f*1.95f+Vector3.up*1.84f+side*2.57f));
  cam.transform.LookAt(center+(rear?f*2.7f+Vector3.up*.86f+side*.58f:Vector3.up*.90f));
 }
}
