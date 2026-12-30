#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
public class SurfaceLab:MonoBehaviour {
 public FieldMotion actor;
 public Shader study;
 public int mode;
 public bool prepared;
 public bool automatic;
 readonly Dictionary<Renderer,Material[]> original=new(),variants=new();
 readonly Dictionary<Material,Material> cache=new();
 public long bytes;
 public void Setup(){
  if(prepared)return;
  if(!study || !study.isSupported)throw new System.Exception("Material study unsupported");
  actor.enabled=false;
  actor.a.speed=0;actor.a.enabled=false;
  foreach(var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)){
   if(!(r is SkinnedMeshRenderer || r is MeshRenderer))continue;
   var list=r.sharedMaterials;
   original[r]=list;
   var copy=(Material[])list.Clone();
   for(int k=0;k<list.Length;k++){
    var source=list[k];
    if(!source || !source.HasProperty("_BaseColor"))continue;
    if(!cache.TryGetValue(source,out var m)){
     m=new Material(study){name="Lab "+source.name};
     m.SetColor("_BaseColor",source.GetColor("_BaseColor"));
     m.SetTexture("_BaseMap",source.GetTexture("_BaseMap"));
     m.SetTextureScale("_BaseMap",source.GetTextureScale("_BaseMap"));
     if(source.GetTexture("_BumpMap"))m.SetTexture("_BumpMap",source.GetTexture("_BumpMap"));
     int type=source.name switch {"Skin"=>1,"Hemp" or "Chestnut" or "Hide" or "Moss"=>2,"Bronze" or "Steel"=>3,_=>0};
     m.SetFloat("_Surface",type);
     cache.Add(source,m);
     bytes+=UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(m);
    }
    copy[k]=m;
   }
   variants[r]=copy;
  }
  prepared=true;Select(0,false);
  Debug.Log($"SURFACE objects={original.Count} materials={cache.Count} bytes={bytes} pipeline={UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline}");
 }
 public void Select(int variant,bool reverse){
  mode=variant;
  foreach(var m in cache.Values)m.SetFloat("_Mode",mode);
  foreach(var item in mode==0?original:variants)item.Key.sharedMaterials=item.Value;
  actor.sun.transform.rotation=Quaternion.Euler(38,reverse?38:143,0);
  actor.sun.color=new Color(1,.85f,.69f);actor.sun.intensity=1.45f;
  var c=actor.cam;
  c.transform.position=actor.transform.position+new Vector3(1.48f,1.36f,2.42f);
  c.transform.LookAt(actor.transform.position+new Vector3(0,.94f,0));
  c.fieldOfView=42;
  c.backgroundColor=new Color(.12f,.165f,.205f);
 }
 bool reverse;
 void Update(){
  if(!prepared){if(actor.elapsed>=1.15f)Setup();return;}
  var k=Keyboard.current;
  if(automatic||k==null)return;
  if(k.lKey.wasPressedThisFrame){reverse=!reverse;Select(mode,reverse);}
  for(int i=0;i<=5;i++)if(k[i==0?Key.Digit0:(Key)((int)Key.Digit1+i-1)].wasPressedThisFrame)Select(i,reverse);
 }
 void OnGUI(){
  if(automatic||!prepared)return;
  GUI.Box(new Rect(10,10,445,44),"0 Lit    1 Argila    2 Pigmento    3 Relevo    4 Superfície    5 Bruma\nL   inverter luz      ·      Estudo "+mode);
 }
 void OnDestroy(){foreach(var m in cache.Values)if(m)Destroy(m);}
}
#endif

