#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Sanctuary {
 public void MeasureEffects(){
  foreach(string run in new[]{"","Left","Block","Root","Back","Front"})EffectsTrial(run);
 }
 void EffectsTrial(string run){
  bool block=run=="Block",left=run=="Left",front=run=="Front",back=run=="Back";
  checking=true;common=false;ResetFight();ResetDefense();
  hero.pos=Vector3.zero;guard.pos=Vector3.forward*1.85f;
  hero.Face(Vector3.forward);guard.Face(Vector3.back);
  hero.velocity=hero.momentum=hero.knock=Vector3.zero;
  guard.StartMove(Move.Flurry);blocking=true;delay=99;
  const int w=512,h=288;
  var old=cam.targetTexture;
  var rt=new RenderTexture(w,h,24);rt.Create();cam.targetTexture=rt;
  cam.transform.position=new Vector3(left?-2.1f:2.1f,1.75f,-2.25f);
  cam.transform.LookAt(new Vector3(0,1.24f,.94f));
  var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
  var shader=UnityEditor.AssetDatabase.LoadAssetAtPath<Shader>("Assets/Editor/Afterglow.shader");
  if(!shader||UnityEditor.ShaderUtil.ShaderHasError(shader))throw new System.Exception("Effect shader");
  var vapor=GameObject.CreatePrimitive(PrimitiveType.Quad);
  vapor.GetComponent<Collider>().enabled=false;
  vapor.transform.SetPositionAndRotation(new Vector3(.42f,front||back?1.2f:1.95f,.2f)+cam.transform.forward*(front?0:2.35f),cam.transform.rotation);
  vapor.transform.localScale=Vector3.one*(front?2.2f:back?3.6f:7.2f);
  var mist=new Material(shader);mist.SetFloat("_Mist",1);
  vapor.GetComponent<Renderer>().sharedMaterial=mist;
  var ribbon=new GameObject("Trace");
  var material=new Material(shader);
  ribbon.AddComponent<MeshRenderer>().sharedMaterial=material;
  var mesh=ribbon.AddComponent<MeshFilter>().sharedMesh=new Mesh();
  var positions=new List<Vector3>();
  var report=new List<string>{"tick,after,mask,pulse,hp,posture,boss,changed,handChanged,bladeChanged,handSD,bladeSD,ms"};
  int hit=-1,side=0;
  for(int tick=1;tick<=145;tick++){
   float dt=1f/120;
   if(!block && tick==47)parryTap=true;
   sparkAge+=dt;
   if(pulse==0)side=SwingSide<0?0:1;
   AdvanceDuel(Vector3.zero,Vector3.forward,dt);
   Pose(hero);Pose(guard);UpdateSparks();
   positions.Add(guard.gloves[side].position);
   if(hit<0 && guard.hit){hit=tick;if(feedback!=(block?"BLOQUEIO":"PARRY"))throw new System.Exception("No parry");}
   if(hit<0 || (tick-hit)%3!=0 || tick-hit>78)continue;
   int last=Min(tick,hit);
   var vertices=new List<Vector3>();var uv=new List<Vector2>();var indices=new List<int>();
   for(int n=Max(1,tick-15);n<=last;n++){
    var p=positions[n-1];float t=1-(tick-n)/15f;
    int k=vertices.Count;
    if(k>0)indices.AddRange(new[]{k-2,k-1,k,k,k-1,k+1});
    vertices.Add(p+cam.transform.up*.14f);vertices.Add(p-cam.transform.up*.14f);
    uv.Add(new Vector2(t,0));uv.Add(new Vector2(t,1));
   }
   mesh.Clear();
   if(indices.Count>0){mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);}
   var hand=cam.WorldToScreenPoint(guard.gloves[pulse==0?side:(SwingSide<0?0:1)].position);
   var blade=cam.WorldToScreenPoint(hero.arm.TransformPoint(Vector3.forward*1.1f));
   Vector4 Pair(Vector3 p,Vector3 q){
    var a=cam.WorldToScreenPoint(p);var b=cam.WorldToScreenPoint(q);
    return new Vector4(a.x,a.y,b.x,b.y);
   }
   mist.SetVector("_Hands",Pair(guard.gloves[0].position,guard.gloves[1].position));
   mist.SetVector("_Edge",Pair(hero.arm.TransformPoint(Vector3.forward*.54f),hero.arm.TransformPoint(Vector3.forward*1.91f)));
   var focusA=cam.WorldToScreenPoint(guard.pos+Vector3.up*1.37f);
   var focusB=cam.WorldToScreenPoint(hero.pos+Vector3.up*1.32f);
   mist.SetVector("_Focus",new Vector4(focusA.x,focusA.y,focusB.x,focusB.y));
   Vector4 outside=Vector4.one*-10000;
   if(run=="Root"||front||back){
    mist.SetVector("_Hands",outside);mist.SetVector("_Edge",outside);
    mist.SetVector("_Focus",run=="Root"?new Vector4(focusA.x,h-focusA.y,focusB.x,h-focusB.y):outside);
   }
   Color32[] original=null;
   var state=(hero.hp,guard.hp,hero.posture,guard.posture,guard.age,hero.age,guard.hit,pulse);
   for(int mask=0;mask<=8;mask++){
    UpdateSparks();
    if((mask&1)==0)foreach(var spark in sparks)spark.gameObject.SetActive(false);
    ribbon.SetActive((mask&2)!=0);vapor.SetActive((mask&4)!=0);
    var timer=System.Diagnostics.Stopwatch.StartNew();cam.Render();timer.Stop();
    var prev=RenderTexture.active;RenderTexture.active=rt;
    tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();RenderTexture.active=prev;
    if((tick-hit==0||tick-hit==12||tick-hit==60)&&(mask==0||mask==7||mask==2))
      System.IO.File.WriteAllBytes($"Logs/Effect{run}{tick-hit}_{mask}.png",tex.EncodeToPNG());
    var data=tex.GetPixels32();if(mask==0)original=data;
    int changed=0;
    bool Different(int i){
     var a=original[i];var b=data[i];
     return Max(Abs(a.r-b.r),Max(Abs(a.g-b.g),Abs(a.b-b.b)))>=12;
    }
    for(int i=0;i<data.Length;i++)if(Different(i))changed++;
    (int count,float sd) Region(Vector3 center){
     int count=0;float sum=0,sq=0;
     int x=RoundToInt(center.x),y=RoundToInt(center.y);
     if(x<16||x>=w-16||y<16||y>=h-16)throw new System.Exception("Framing "+center);
     for(int a=x-16;a<x+16;a++)for(int b=y-16;b<y+16;b++){
      int i=b*w+a;var c=data[i];if(Different(i))count++;
      float l=.2126f*c.r+.7152f*c.g+.0722f*c.b;sum+=l;sq+=l*l;
     }
     return (count,Sqrt(Max(0,sq/1024-Pow(sum/1024,2))));
    }
    var fist=Region(hand);var edge=Region(blade);
    if(state!=(hero.hp,guard.hp,hero.posture,guard.posture,guard.age,hero.age,guard.hit,pulse))throw new System.Exception("Simulation changed");
    report.Add(System.FormattableString.Invariant($"{tick},{tick-hit},{mask},{pulse},{hero.hp},{hero.posture:F3},{guard.posture:F3},{changed},{fist.count},{edge.count},{fist.sd:F3},{edge.sd:F3},{timer.Elapsed.TotalMilliseconds:F4}"));
   }
   UpdateSparks();
  }
  if(report.Count!=244)throw new System.Exception("Coverage "+report.Count);
  System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Effects"+run+".csv",report);
  ribbon.SetActive(false);vapor.SetActive(false);cam.targetTexture=old;rt.Release();Destroy(rt);Destroy(tex);Destroy(vapor);Destroy(ribbon);Destroy(material);Destroy(mist);Destroy(mesh);
 }
}
#endif






