using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;
public static class CinzaPackages {
 public static void Extras(){Add(new[]{"com.unity.ai.navigation","com.unity.probuilder","com.unity.recorder"});}
 public static void Install(){Add(new[]{"com.unity.animation.rigging@6.7.0","com.unity.cinemachine@6.7.0","com.unity.visualeffectgraph@17.7.0"});}
 static void Add(string[] ids){
  var r=Client.AddAndRemove(ids,new string[0]);
  double end=EditorApplication.timeSinceStartup+300;
  EditorApplication.update+=Poll;
  void Poll(){
   if(!r.IsCompleted && EditorApplication.timeSinceStartup<end)return;
   EditorApplication.update-=Poll;
   if(!r.IsCompleted||r.Status!=StatusCode.Success){Debug.LogError(r.Error?.message??"Timeout");EditorApplication.Exit(1);return;}
   Debug.Log("CINZA UPM OK");EditorApplication.Exit(0);
  }
 }
}

