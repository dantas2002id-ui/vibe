using UnityEditor;
using UnityEditor.Build.Reporting;
public static class CinzaBuild {
 public static void Windows(){
    PlayerSettings.fullScreenMode=UnityEngine.FullScreenMode.Windowed;
    PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
    var r=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/SampleScene.unity"},"Build/Cinza.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
    if(r.summary.result!=BuildResult.Succeeded) throw new System.Exception("Falha de build");
 }
}
