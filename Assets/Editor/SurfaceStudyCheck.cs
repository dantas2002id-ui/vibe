using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
[InitializeOnLoad]
public static class SurfaceStudyCheck {
 const string Key="Cinza.MaterialStudy";
 static int index,frame;
 static RenderTexture rt;
 static List<string> report=new();
 static Vector3 pose;
 static int last=-1;
 static SurfaceStudyCheck(){EditorApplication.update+=Tick;}
 public static void Run()=>Start(false);
 public static void Reverse()=>Start(true);
 static void Start(bool reverse){
  SessionState.SetBool(Key+".reverse",reverse);
  const string path="Assets/MaterialLab/Surface.unity";
  if(!File.Exists(path)){
   var scene=EditorSceneManager.OpenScene("Assets/FieldLab/Field.unity");
   var lab=new GameObject("Surface study").AddComponent<SurfaceLab>();
   lab.actor=Object.FindAnyObjectByType<FieldMotion>();
   lab.study=AssetDatabase.LoadAssetAtPath<Shader>("Assets/MaterialLab/Warden.shader");
   if(!lab.study||!lab.actor||!EditorSceneManager.SaveScene(scene,path))throw new System.Exception("Scene");
  }else EditorSceneManager.OpenScene(path);
  SessionState.SetBool(Key,true);
  EditorApplication.EnterPlaymode();
 }
 static void Tick(){
  if(!SessionState.GetBool(Key,false)||!Application.isPlaying||Time.frameCount==last)return;
  try{
   last=Time.frameCount;Time.captureFramerate=60;
   var lab=Object.FindAnyObjectByType<SurfaceLab>();
   if(!lab)return;
   if(Object.FindAnyObjectByType<Sanctuary>()||Object.FindObjectsByType<FieldMotion>(FindObjectsSortMode.None).Length!=1)throw new System.Exception("Scene isolation");
   lab.automatic=true;
   if(ShaderUtil.ShaderHasError(lab.study))throw new System.Exception("Shader compile");
   if(!lab.prepared){if(Time.frameCount>300)throw new System.Exception("Setup timeout");return;}
   var cam=lab.actor.cam;
   if(!rt){
    rt=new RenderTexture(640,640,24,RenderTextureFormat.ARGB32);rt.Create();
    report.Add("mode,reverse,frame,cpuRenderMs,gpuFrameMs,driftMm,rtBytes,materialBytes");
    pose=lab.actor.a.GetBoneTransform(HumanBodyBones.Head).position;
    cam.targetTexture=rt;
   }
   bool reverse=SessionState.GetBool(Key+".reverse",false);
   int sample=reverse?11-index:index;
   if(frame==0)lab.Select(sample%6,sample>=6);
   var timer=System.Diagnostics.Stopwatch.StartNew();
   cam.Render();timer.Stop();
   FrameTimingManager.CaptureFrameTimings();
   var times=new FrameTiming[1];
   double gpu=FrameTimingManager.GetLatestTimings(1,times)>0?times[0].gpuFrameTime:0;
   float drift=1000*Vector3.Distance(pose,lab.actor.a.GetBoneTransform(HumanBodyBones.Head).position);
   if(frame>=8)report.Add(System.FormattableString.Invariant($"{sample%6},{sample/6},{frame},{timer.Elapsed.TotalMilliseconds:F5},{gpu:F5},{drift:F4},{UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(rt)},{lab.bytes}"));
   if(++frame<32)return;
   var old=RenderTexture.active;
   RenderTexture.active=rt;
   var img=new Texture2D(640,640,TextureFormat.RGB24,false);
   img.ReadPixels(new Rect(0,0,640,640),0,0);img.Apply();
   File.WriteAllBytes((reverse?"Logs/ReverseMaterial":"Logs/Material")+sample+".png",img.EncodeToPNG());
   RenderTexture.active=old;Object.Destroy(img);
   frame=0;
   if(++index<12)return;
   cam.targetTexture=null;rt.Release();Object.Destroy(rt);
   File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Surface"+(reverse?"Reverse":"")+".csv",report);
   SessionState.SetBool(Key,false);
   Debug.Log("SURFACE PASS");EditorApplication.Exit(0);
  }catch(System.Exception e){Debug.LogException(e);SessionState.SetBool(Key,false);EditorApplication.Exit(1);}
 }
}


