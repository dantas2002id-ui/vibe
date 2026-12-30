using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
[InitializeOnLoad]
public static class FieldCheck {
 const string key="Field.Run";
 static FieldCheck(){EditorApplication.update+=Tick;}
 public static void Run(){
  EditorSceneManager.OpenScene("Assets/FieldLab/Field.unity");
  SessionState.SetBool(key+".bad",false);SessionState.SetInt(key,0);EditorApplication.EnterPlaymode();
 }
 static void Tick(){
  int n=SessionState.GetInt(key,-1);
  if(n<0||!Application.isPlaying)return;
  Time.captureFramerate=30;
  var actor=Object.FindAnyObjectByType<FieldMotion>();
  if(!actor)return;
  float[] times={1.7f,3.91f,5.83f,7.1f,8.42f,9.52f,10.4f,11.7f,13.1f,14.3f,15.6f,16.4f,17.8f,18.27f,19.39f,19.73f,20.48f,21.87f,22.85f,24.1f,26.8f,31,32.2f,43.35f,44.72f,51.6f,52.2f,67.8f};
  if(n==times.Length){
   SessionState.SetInt(key,-1);
   bool ok=!SessionState.GetBool(key+".bad",false)&&actor.corrections==11&&actor.maxGuardError<.05f&&actor.checks>1200&&!GameObject.Find("Cinza")&&actor.a.isHuman;
   Debug.Log("FIELD END "+ok+" "+actor.checks+" corrections="+actor.corrections+" maxGuard="+actor.maxGuardError);EditorApplication.Exit(ok?0:1);return;
  }
  if(actor.elapsed<times[n])return;
  float Distance(HumanBodyBones foot){
   var p=actor.a.GetBoneTransform(foot).position;
   return Physics.Raycast(p+Vector3.up*.45f,Vector3.down,out var h,1.6f,1)?p.y-h.point.y-.098f:99;
  }
  float dl=Distance(HumanBodyBones.LeftFoot), dr=Distance(HumanBodyBones.RightFoot);
  Debug.Log($"FIELD SAMPLE {n} {actor.phase} gap={actor.gripGap:F3} second={actor.secondGap:F3} floor={dl:F3}/{dr:F3} pos={actor.transform.position}");
  if(n<=8||n==22){
   float support=99;
   foreach(var shoe in actor.GetComponentsInChildren<SkinnedMeshRenderer>()){
    if(!shoe.name.StartsWith("Sole"))continue;
    var mesh=new Mesh();shoe.BakeMesh(mesh);
    float low=99;
    foreach(var v in mesh.vertices){
     var point=shoe.transform.position+shoe.transform.rotation*v;
     if(Physics.Raycast(point+Vector3.up*.45f,Vector3.down,out var h,1.5f,1))low=Mathf.Min(low,point.y-h.point.y);
    }
    Debug.Log($"SOLE {n} {shoe.name} {low:F4} local={mesh.bounds.center}");
    support=Mathf.Min(support,low);
    Object.Destroy(mesh);
   }
   if(Mathf.Abs(support)>.012f)SessionState.SetBool(key+".bad",true);
  }
  var cam=actor.cam;
  var rt=RenderTexture.GetTemporary(512,512,24);
  var old=RenderTexture.active;
  cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
  var image=new Texture2D(512,512,TextureFormat.RGB24,false);
  image.ReadPixels(new Rect(0,0,512,512),0,0);image.Apply();
  File.WriteAllBytes("Logs/Field"+n+".png",image.EncodeToPNG());
  Object.Destroy(image);cam.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
  SessionState.SetInt(key,n+1);actor.rear=n>=20&&n<24;actor.inspect=n>=24;
 }
}








