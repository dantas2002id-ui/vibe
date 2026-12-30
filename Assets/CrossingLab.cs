#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

[DefaultExecutionOrder(500)]
public class CrossingLab:MonoBehaviour {
 public Sanctuary game;
 public bool automatic;
 public float progress;
 public int detailChanges;
 public bool detail;
 public float interior;
 AudioSource air;
 AudioClip sound;
 public sealed class Breeze {
  uint seed=8707;
  float deep,mid,high,inside;
  public float Sample(float target,float rate){
   seed=unchecked(1664525u*seed+1013904223u);
   float white=(seed>>8)*(1f/8388608)-1;
   float dt=1f/rate;
   inside+=(target-inside)*Min(1,dt*12);
   deep+=(white-deep)*Min(1,dt*900);
   mid+=(white-mid)*Min(1,dt*4400);
   high+=(white-high)*Min(1,dt*14500);
   return (deep*.19f+(mid-deep)*.09f+(high-mid)*.018f)*(1-inside)+deep*.095f*inside;
  }
 }
 readonly Breeze wind=new Breeze();
 volatile float mix;
 int sampleRate;
 void Fill(float[] data){
  for(int i=0;i<data.Length;i++)data[i]=wind.Sample(mix,sampleRate);
 }
 void OnDestroy(){
  if(air)air.Stop();
  if(sound)Destroy(sound);
 }
 public Camera Lens=>game.LabCamera;
 void Start(){
  game=Object.FindAnyObjectByType<Sanctuary>();
  if(!game)return;
  game.enabled=false;
  game.BuildCrossing();
  if(!Application.isBatchMode){
   if(!Object.FindAnyObjectByType<AudioListener>())Lens.gameObject.AddComponent<AudioListener>();
   sampleRate=Max(8000,AudioSettings.outputSampleRate);
   sound=AudioClip.Create("Vento entre as pedras",sampleRate*4,1,sampleRate,true,Fill);
   air=gameObject.AddComponent<AudioSource>();air.clip=sound;air.loop=true;air.Play();
  }
  Cursor.lockState=CursorLockMode.None;
  Frame(0);
 }
 public void Frame(float t){
  progress=Clamp01(t);
  float z=Lerp(-6.4f,3.15f,progress);
  bool next=detail?z> -5.6f:z> -4.8f;
  if(next!=detail)detailChanges++;
  detail=next;
  interior=SmoothStep(0,1,InverseLerp(-1.1f,1.1f,z));
  mix=interior;
  game.ViewCrossing(z,interior,detail);
 }
 void Update(){
  if(automatic||!game)return;
  var k=Keyboard.current;if(k==null)return;
  if(k.digit1Key.wasPressedThisFrame)Frame(0);
  if(k.digit2Key.wasPressedThisFrame)Frame(.57f);
  if(k.digit3Key.wasPressedThisFrame)Frame(1);
  Frame(progress+Time.deltaTime*.22f*((k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0)));
 }
 void OnGUI(){
  if(automatic||!game)return;
  GUI.Box(new Rect(14,14,365,46),"W / S   atravessar         1 / 2 / 3   vistas\n"+(interior<.1f?"Trilha":interior>.9f?"Capela":"Limiar")+"    ·    "+(detail?"Detalhes próximos":"Silhueta"));
 }
}
public partial class Sanctuary {
 Transform relics;
 public Camera LabCamera=>cam;
 public void BuildCrossing(){
  hero.root.gameObject.SetActive(false);guard.root.gameObject.SetActive(false);
  var source=GameObject.CreatePrimitive(PrimitiveType.Cube);
  var b=new GroveBatch(source.GetComponent<MeshFilter>().sharedMesh);
  Destroy(source);
  var seed=Random.state;Random.InitState(872);
  void Stone(Vector3 at,Vector3 size){
   string[] colors={"686359","545758","4f5250","595451","625e54"};
   b.Block(at,size,colors[Random.Range(0,colors.Length)],R(-1.5f,1.5f));
  }
  for(int i=-4;i<5;i++)for(int j=-8;j<=8;j++){
   if(j<0&&Abs(i)>1)continue;
   Stone(V(i*.63f,.013f,j*.65f),V(.614f,.055f,.637f));
  }
  foreach(int side in new[]{-1,1}){
   for(int j=0;j<10;j++){
    for(int i=0;i<3;i++){
     if(j>6+i)continue;
     Stone(V(side*(1.37f+.69f*i),.24f+j*.39f,0),V(.68f,.38f,.62f));
    }
    for(int i=1;i<8;i++){
     if(j>5&&i%3==1)continue;
     Stone(V(side*2.73f,.24f+j*.39f,i*.71f),V(.46f,.38f,.70f));
    }
    for(int i=0;i<4;i++)Stone(V(side*(.34f+i*.68f),.24f+j*.39f,5.55f),V(.67f,.38f,.52f));
   }
   for(int k=0;k<3;k++){
    float z=k*2.52f;
    float x=side*(k==0?1.38f:2.23f);
    for(int i=0;i<6;i++)Stone(V(x,.25f+i*.42f,z),V(.66f,.405f,.91f));
    foreach(float y in new[]{.22f,2.47f,2.62f})Stone(V(x,y,z),V(.89f,.15f,1.05f));
   }
   for(int i=0;i<22;i++){
    float x=side*R(1.2f,3.5f),z=R(-3,-.5f);
    Stone(V(x,R(.03f,.14f),z),V(R(.16f,.46f),R(.12f,.27f),R(.19f,.51f)));
    if(i%2==0)Grass(b,V(x,.09f,z),R(.27f,.48f));
   }
  }
  Place(b,Vector3.zero);
  var shader=UnityEditor.AssetDatabase.LoadAssetAtPath<Shader>("Assets/Editor/Vigil.shader");
  var rock=new Material(shader);
  var carving=new Material(shader);carving.SetFloat("_UseTint",0);
  terrain.GetChild(terrain.childCount-1).GetComponent<Renderer>().sharedMaterial=rock;
  palette.Add("LabStone",rock);palette.Add("LabCarved",carving);
  var gate=Node(terrain,"Arco",Vector3.zero);
  for(int i=-8;i<=8;i++){
   float a=i*PI/17;
   var t=Box(gate,V(Sin(a)*1.29f,2.62f+Cos(a)*1.29f,0),V(.226f,i==0?.75f:.53f,.83f),i==0?"91816a":"6c675e");
   t.localRotation=Quaternion.Euler(0,0,-a*Rad2Deg);
  }
  for(int i=0;i<3;i++)Box(gate,V(0,.18f+i*.28f,4.78f),V(1.82f-i*.12f,.28f,1-i*.1f),"57514a");
  Box(gate,V(0,.95f,4.78f),V(2.15f,.18f,.92f),"92816c");
  var circle=Node(gate,"Vigília",V(0,2.21f,5.18f));
  for(int i=0;i<32;i++){
   float a=i*PI/16;
   var t=Box(circle,V(Sin(a)*.75f,Cos(a)*.75f,0),V(.143f,i%4==0?.26f:.077f,.09f),i%4==0?"+ffe596":"+e39439");
   t.localRotation=Quaternion.Euler(0,0,-a*Rad2Deg);
  }
  Box(circle,Vector3.zero,V(.065f,1.87f,.13f),"+ffcd80");
  Box(circle,Vector3.zero,V(.32f,.32f,.14f),"+fff3bf").localRotation=Quaternion.Euler(0,0,45);
  foreach(int side in new[]{-1,1}){
   var holder=V(side*1.38f,1.55f,-.72f);
   Box(gate,holder,V(.36f,.11f,.36f),"524438");
   Box(gate,holder+V(0,-.18f,.09f),V(.13f,.34f,.2f),"584731");
   for(int i=0;i<7;i++){
    var flame=Box(gate,holder+V(R(-.085f,.085f),.16f,R(-.08f,.08f)),V(.041f,R(.16f,.38f),.043f),i%2==0?"+ff8b26":"+ffe9a0");
    flame.localRotation=Quaternion.Euler(R(-16,16),0,R(-20,20));
   }
   for(int i=0;i<22;i++){
    float x=side*R(1.3f,2.78f),top=R(2.78f,3.22f);
    for(int j=0;j<Random.Range(3,14);j++){
     float y=top-.074f*j;
     var leaf=Box(gate,V(x+Sin(i+j)*.05f,y,-.53f),V(.064f,.106f,.021f),j%3==0?"485f31":"233827");
     leaf.localRotation=Quaternion.Euler(12,i*11,Sin(i+j)*45);
    }
   }
  }
  foreach(int side in new[]{-1,1}){
   for(int j=0;j<6;j++){
    Box(gate,V(side*2.24f,.18f+j*.39f,-.44f),V(.36f,.37f,.48f),"635f51");
   }
   for(int j=0;j<9;j++){
    var strand=Box(gate,V(side*(1.43f+j*.074f),2.28f+R(-.045f,.045f),5.18f),V(.076f,1.94f+R(-.18f,.18f),.055f),j%2==0?"5f241e":"481b17");
    strand.localRotation=Quaternion.Euler(R(-3,3),0,0);
   }
   for(int j=0;j<9;j++){
    Box(gate,V(side*(1.43f+j*.074f),1.62f+.065f*Abs(j-4),5.094f),V(.073f,.049f,.03f),"c48a48");
   }
   for(int j=0;j<15;j++){
    float x=side*R(.87f,1.9f);
    Box(gate,V(x,.09f,R(-4.7f,-.8f)),V(R(.12f,.26f),R(.035f,.13f),R(.12f,.28f)),"59575a",R(0,180));
   }
   for(int j=0;j<5;j++){
    float x=side*R(.74f,1.19f);
    Box(gate,V(x,.051f,3.8f+j*.12f),V(.2f,.024f,.17f),"796d56",R(0,180));
   }
  }
  for(int j=0;j<5;j++)Box(gate,V(0,3.86f,1+j),V(5.4f,.19f,.22f),"282020");
  foreach(var r in gate.GetComponentsInChildren<Renderer>()){
    if(r.sharedMaterial.GetFloat("_Glow")<.5f && r.transform.localScale.x>.16f)r.sharedMaterial=carving;
  }
  relics=Node(gate,"Oferendas",Vector3.zero);
  for(int i=0;i<24;i++){
   float x=(i%2==0?-1:1)*R(.4f,1.02f),z=R(4.39f,5.04f),h=R(.075f,.32f);
   Box(relics,V(x,1.04f+h*.5f,z),V(.045f,h*.5f,.045f),"d8b58a",0,true);
   Box(relics,V(x,1.07f+h,z),V(.026f,.062f,.026f),"+ffc454");
  }
  Random.state=seed;
 }
 public void ViewCrossing(float z,float blend,bool detail){
  relics.gameObject.SetActive(detail);
  cam.transform.position=V(.46f*Cos(z*.61f),1.56f,z);
  cam.transform.LookAt(V(0,Lerp(1.81f,2.0f,blend),5));
  cam.fieldOfView=Lerp(57,79,blend);
  woods.SetVector("_Fighters",new Vector4(100,100,100,100));
  StudyLight();
 }
}
#endif


