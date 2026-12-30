using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
[InitializeOnLoad]
public static class CrossingCheck {
 const string Key="Cinza.Crossing";
 static CrossingCheck(){EditorApplication.update+=Tick;}
 public static void Run(){
  const string path="Assets/Scenes/CrossingLab.unity";
  if(!File.Exists(path)){
   var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   new GameObject("Capela").AddComponent<CrossingLab>();
   if(!EditorSceneManager.SaveScene(scene,path))throw new System.Exception("Scene");
  }else EditorSceneManager.OpenScene(path);
  SessionState.SetBool(Key,true);EditorApplication.EnterPlaymode();
 }
 static void Tick(){
  if(!SessionState.GetBool(Key,false)||!Application.isPlaying||Time.frameCount<4)return;
  SessionState.SetBool(Key,false);
  try{
   var lab=Object.FindAnyObjectByType<CrossingLab>();lab.automatic=true;
   var cam=lab.Lens;
   var rt=new RenderTexture(640,360,24);rt.Create();cam.targetTexture=rt;
   var tex=new Texture2D(640,360,TextureFormat.RGB24,false);
   var rows=new List<string>{"step,z,blend,near,transitions,luma,ms"};
   for(int i=0;i<=200;i++){
    float t=1-Mathf.Abs(i-100)*.01f;
    var timer=System.Diagnostics.Stopwatch.StartNew();
    lab.Frame(t);cam.Render();timer.Stop();
    var old=RenderTexture.active;RenderTexture.active=rt;
    tex.ReadPixels(new Rect(0,0,640,360),0,0);tex.Apply();RenderTexture.active=old;
    if(i==0||i==32||i==57||i==72||i==100||i==200)
      File.WriteAllBytes($"Logs/Crossing{i}.png",tex.EncodeToPNG());
    double sum=0;
    foreach(var c in tex.GetPixels32())sum+=.2126*c.r+.7152*c.g+.0722*c.b;
    rows.Add(System.FormattableString.Invariant($"{i},{cam.transform.position.z:F3},{lab.interior:F5},{lab.detail},{lab.detailChanges},{sum/230400:F4},{timer.Elapsed.TotalMilliseconds:F4}"));
   }
   if(lab.detailChanges!=2)throw new System.Exception("Activation");
   for(int i=0;i<60;i++)lab.Frame(.15f+.008f*Mathf.Sin(i));
   if(lab.detailChanges!=2)throw new System.Exception("Jitter");
   File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Crossing.csv",rows);
   cam.targetTexture=null;rt.Release();Object.Destroy(rt);Object.Destroy(tex);
   var wind=new CrossingLab.Breeze();
   var samples=new List<string>{"step,blend,rms,peak,delta"};
   float before=0;
   for(int i=0;i<=200;i++){
    lab.Frame(1-Mathf.Abs(i-100)*.01f);
    double energy=0;float peak=0,delta=0;
    for(int j=0;j<2400;j++){
     float value=wind.Sample(lab.interior,48000);
     energy+=value*value;
     peak=Mathf.Max(peak,Mathf.Abs(value));
     delta=Mathf.Max(delta,Mathf.Abs(value-before));before=value;
    }
    if(peak>=1||energy<=0)throw new System.Exception("Signal");
    samples.Add(System.FormattableString.Invariant($"{i},{lab.interior:F5},{System.Math.Sqrt(energy/2400):F6},{peak:F6},{delta:F6}"));
   }
   File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/CrossingAudio.csv",samples);
   Debug.Log("CROSSING PASS");EditorApplication.Exit(0);
  }catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
 }
}

