using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;
[InitializeOnLoad]
public static class EffectResearch {
 const string key="Cinza.EffectResearch";
 static EffectResearch(){EditorApplication.update+=Poll;}
 public static void Run(){
  const string file="Assets/Scenes/ResearchArena.unity";
  if(!System.IO.File.Exists(file)){
   var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   new GameObject("Research controls").AddComponent<ResearchArena>();
   if(!EditorSceneManager.SaveScene(s,file))throw new Exception("Scene save");
  } else EditorSceneManager.OpenScene(file);
  SessionState.SetBool(key,true);
  EditorApplication.EnterPlaymode();
 }
 static void Poll(){
  if(!SessionState.GetBool(key,false)||!Application.isPlaying||Time.frameCount<3)return;
  SessionState.SetBool(key,false);
  try{
   var game=UnityEngine.Object.FindAnyObjectByType<Sanctuary>();
   game.MeasureEffects();
   Debug.Log("EFFECT PASS");
   EditorApplication.Exit(0);
  }catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
 }
}

