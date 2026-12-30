using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System;
[InitializeOnLoad]
public static class DuelResearch {
 const string key="Cinza.DuelResearch";
 static DuelResearch(){EditorApplication.update+=Poll;}
 public static void EdgeOnly(){SessionState.SetBool(key+".edgeonly",true);Run();}
 public static void Space(){SessionState.SetBool(key+".space",true);Run();}
 public static void Rim(){SessionState.SetBool(key+".rim",true);Run();}
 public static void Retreat(){SessionState.SetBool(key+".retreat",true);Run();}
 public static void Matched(){SessionState.SetBool(key+".matched",true);Run();}
 public static void Encounters(){SessionState.SetBool(key+".encounters",true);Run();}
 public static void Boundary(){SessionState.SetBool(key+".boundary",true);Run();}
 public static void Holdout(){SessionState.SetBool(key+".holdout",true);Run();}
 public static void Pursuit(){SessionState.SetBool(key+".pursuit",true);Run();}
 public static void RampContact(){SessionState.SetBool(key+".rampContact",true);Run();}
 public static void Bounds(){SessionState.SetBool(key+".bounds",true);Run();}
 public static void MovingContact(){SessionState.SetBool(key+".moving",true);Run();}
 public static void Micro(){SessionState.SetBool(key+".micro",true);Run();}
 public static void PairFine(){SessionState.SetBool(key+".pairfine",true);Run();}
 public static void PairClock(){SessionState.SetBool(key+".pairclock",true);Run();}
 public static void Repeat(){SessionState.SetBool(key+".repeat",true);Run();}
 public static void Deadline(){SessionState.SetBool(key+".deadline",true);Run();}
 public static void Variable(){SessionState.SetBool(key+".variable",true);Run();}
 public static void Onset(){SessionState.SetBool(key+".onset",true);Run();}
 public static void Fringe(){SessionState.SetBool(key+".fringe",true);Run();}
 public static void StrikeClock(){SessionState.SetBool(key+".strikeClock",true);Run();}
 public static void Cadence(){SessionState.SetBool(key+".cadence",true);Run();}
 public static void Timing(){SessionState.SetBool(key+".timing",true);Run();}
 public static void Parry(){SessionState.SetBool(key+".parry",true);Run();}
 public static void Protection(){SessionState.SetBool(key+".protection",true);Run();}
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
   if(SessionState.GetBool(key+".matched",false)){
    SessionState.SetBool(key+".matched",false);
    game.MeasureMatched();
   }else if(SessionState.GetBool(key+".retreat",false)){
    SessionState.SetBool(key+".retreat",false);
    game.MeasureMatched(true);
   }else if(SessionState.GetBool(key+".rim",false)){
    SessionState.SetBool(key+".rim",false);
    game.MeasureMatched(true,true);
   }else if(SessionState.GetBool(key+".space",false)){
    SessionState.SetBool(key+".space",false);
    game.MeasureMatched(true,true,true);
   }else if(SessionState.GetBool(key+".edgeonly",false)){
    SessionState.SetBool(key+".edgeonly",false);
    game.MeasureEdgeOnly();
   }else if(SessionState.GetBool(key+".encounters",false)){
    SessionState.SetBool(key+".encounters",false);
    game.MeasureEncounters();
   }else if(SessionState.GetBool(key+".boundary",false)){
    SessionState.SetBool(key+".boundary",false);
    game.MeasurePursuit(true,true);
   }else if(SessionState.GetBool(key+".holdout",false)){
    SessionState.SetBool(key+".holdout",false);
    game.MeasurePursuit(true);
   }else if(SessionState.GetBool(key+".pursuit",false)){
    SessionState.SetBool(key+".pursuit",false);
    game.MeasurePursuit();
   }else if(SessionState.GetBool(key+".rampContact",false)){
    SessionState.SetBool(key+".rampContact",false);
    game.MeasureMovingContact(true,true);
   }else if(SessionState.GetBool(key+".bounds",false)){
    SessionState.SetBool(key+".bounds",false);
    game.MeasureMovingContact(true);
   }else if(SessionState.GetBool(key+".moving",false)){
    SessionState.SetBool(key+".moving",false);
    game.MeasureMovingContact();
   }else if(SessionState.GetBool(key+".micro",false)){
    SessionState.SetBool(key+".micro",false);
    game.MeasureMicro();
   }else if(SessionState.GetBool(key+".variable",false)){
    SessionState.SetBool(key+".variable",false);
    game.MeasureVariable();
   }else if(SessionState.GetBool(key+".deadline",false)){
    SessionState.SetBool(key+".deadline",false);
    game.MeasureDeadline();
   }else if(SessionState.GetBool(key+".repeat",false)){
    SessionState.SetBool(key+".repeat",false);
    game.MeasureRepeat();
   }else if(SessionState.GetBool(key+".pairclock",false)){
    SessionState.SetBool(key+".pairclock",false);
    game.MeasurePairClock();
   }else if(SessionState.GetBool(key+".pairfine",false)){
    SessionState.SetBool(key+".pairfine",false);
    game.MeasurePairClock(true);
   }else if(SessionState.GetBool(key+".onset",false)){
    SessionState.SetBool(key+".onset",false);
    game.MeasureOnset();
   }else if(SessionState.GetBool(key+".fringe",false)){
    SessionState.SetBool(key+".fringe",false);
    game.MeasureFringe();
   }else if(SessionState.GetBool(key+".strikeClock",false)){
    SessionState.SetBool(key+".strikeClock",false);
    game.MeasureStrikeClock();
   }else if(SessionState.GetBool(key+".cadence",false)){
    SessionState.SetBool(key+".cadence",false);
    game.MeasureCadence();
   }else if(SessionState.GetBool(key+".timing",false)){
    SessionState.SetBool(key+".timing",false);
    UnityEngine.Object.FindAnyObjectByType<ResearchArena>().CheckTiming(game);
   }else if(SessionState.GetBool(key+".parry",false)){
    SessionState.SetBool(key+".parry",false);
    game.MeasureParry();
   }else if(SessionState.GetBool(key+".protection",false)){
    SessionState.SetBool(key+".protection",false);
    game.MeasureProtection();
    game.CheckHeavyControls();
   }else game.MeasureDuel();
   Debug.Log("RESEARCH PASS");
   EditorApplication.Exit(0);
  }catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}
 }
}
