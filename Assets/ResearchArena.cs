#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[DefaultExecutionOrder(-150)]
public partial class ResearchArena:MonoBehaviour {
 Sanctuary trial;
 void OnDisable(){StopTiming();if(trial)trial.EndRecovery();trial=null;}
 void OnGUI(){
  if(timing){DrawTiming();return;}
  if(!trial)return;
  GUI.depth=-100;
  GUI.Box(new Rect((Screen.width-540)*.5f,Screen.height*.68f,540,90),trial.RecoveryText());
 }
 void Update(){
  var k=Keyboard.current;
  if(k==null)return;
  int preset=k.digit7Key.wasPressedThisFrame?1:k.digit8Key.wasPressedThisFrame?2:k.digit9Key.wasPressedThisFrame?3:0;
  int mode=k.digit4Key.wasPressedThisFrame?1:k.digit5Key.wasPressedThisFrame?2:k.digit6Key.wasPressedThisFrame?3:0;
  if(TimingControls(k,mode!=0||preset!=0))return;
  if(trial && (preset!=0||k.digit0Key.wasPressedThisFrame)){trial.EndRecovery();trial=null;}
  if(mode>0){
   var game=Object.FindAnyObjectByType<Sanctuary>();
   if(game && game.BeginRecovery(mode,k.leftShiftKey.isPressed?1:k.leftCtrlKey.isPressed?2:0,k.mKey.isPressed))trial=game;
  }
  if(trial){trial.RecoveryFrame(Time.unscaledDeltaTime,k.spaceKey.wasPressedThisFrame,true);return;}
  if(preset!=0)Object.FindAnyObjectByType<Sanctuary>()?.ResearchPreset(preset);
 }
}
public partial class Sanctuary {
 public void ResearchPreset(int preset){
  common=false;ResetFight();delay=.6f;
  hero.pos=Vector3.zero;guard.pos=Vector3.forward*(preset==3?5.5f:2.25f);
  hero.Face(Vector3.forward);guard.Face(Vector3.back);
  if(preset==1)hero.posture=84;
  if(preset==2)guard.posture=80;
  if(preset==3)for(int i=0;i<3;i++)RememberSpell();
 }
 public void MeasureDuel(){
  const string path="Docs/TechnicalResearch/ComparativeResults/";
  var report=new List<string>();

  void Log(System.FormattableString line)=>report.Add(System.FormattableString.Invariant(line));
  void Check(bool pass,string name){if(!pass)throw new System.Exception(name);}
  void Save(string file){System.IO.File.WriteAllLines(path+file+".csv",report);report.Clear();}
  void Init(){
   common=false;ResetFight();ResetDefense();
   guard.pos=new Vector3(5,0,4);hero.pos=Vector3.zero;hero.Face(Vector3.forward);
   delay=99;freeze=0;pending=Move.Idle;stamina=100;
   hero.velocity=hero.knock=Vector3.zero;hero.quiet=0;
   System.Array.Clear(memory,0,memory.Length);
  }
  report.Add("Hz,input,firstProtectedMs,lastProtectedMs,exitMs,x,z,speed,peak,at325");
  foreach(int hz in new[]{30,60,90,120,144}){
   foreach(string label in new[]{"release","hold","reverse","strafe"}){
    Init();Queue(Move.Roll,Vector3.forward);
    Vector3 dir=label=="hold"?Vector3.forward:label=="reverse"?Vector3.back:label=="strafe"?Vector3.right:Vector3.zero;
    float begin=-1,end=0,peak=0,near=0;
    int i=0;
    for(i=1;i<=hz;i++){
     var prev=hero.pos;
     AdvanceDuel(dir,Vector3.forward,1f/hz);
     peak=Mathf.Max(peak,(hero.pos-prev).magnitude*hz);
     if(Safe){if(begin<0)begin=i*1000f/hz;end=i*1000f/hz;}
     if(i==Mathf.CeilToInt(.325f*hz))near=hero.pos.z;
     if(hero.move!=Move.Roll)break;
    }
    Check(begin>0&&end<321&&i<hz,"roll");
    Log($"{hz},{label},{begin:F3},{end:F3},{i*1000f/hz:F3},{hero.pos.x:F5},{hero.pos.z:F5},{hero.velocity.magnitude:F3},{peak:F3},{near:F4}");
   }
  }
  Save("RollControl");
  report.Add("hz,runMs,stopMs,stopDistance,reverseMs,turn180Ms");
  foreach(int hz in new[]{30,60,90,120,144}){
   Init();float dt=1f/hz;
   int Until(System.Func<bool> done,System.Action step){
    for(int n=1;n<=hz*2;n++){step();if(done())return n;}
    throw new System.Exception("Timeout");
   }
   int run=Until(()=>hero.velocity.z>=4.599f,()=>Walk(hero,Vector3.forward*4.6f,dt));
   float start=hero.pos.z;
   int stop=Until(()=>hero.velocity.magnitude<.001f,()=>Walk(hero,Vector3.zero,dt));
   float distance=hero.pos.z-start;
   hero.velocity=Vector3.forward*4.6f;
   int reverse=Until(()=>hero.velocity.z< -4.599f,()=>Walk(hero,Vector3.back*4.6f,dt));
   int turn=Until(()=>Vector3.Angle(hero.root.forward,Vector3.back)<.1f,()=>Turn(hero,Vector3.back,dt));
   Log($"{hz},{run*dt*1000:F2},{stop*dt*1000:F2},{distance:F5},{reverse*dt*1000:F2},{turn*dt*1000:F2}");
  }
  Save("Movement");
  report.Add("misses,ms,defended,perfect,posture,enemy,freeze");
  for(int miss=0;miss<=4;miss++)for(int tick=0;tick<=27;tick++){
   Init();blocking=true;
   for(int j=0;j<miss;j++){
    parryTap=true;UpdateDefense(.001f);
    for(int k=0;k<24;k++)UpdateDefense(1f/120);
   }
   parryTap=true;UpdateDefense(.001f);
   for(int k=0;k<tick;k++)UpdateDefense(1f/120);
   bool ok=Deflect(Vector3.back);
   Log($"{miss},{tick*1000f/120:F3},{ok},{guard.posture>0},{hero.posture:F2},{guard.posture:F2},{freeze:F3}");
   Check(ok,"guard");
  }
  Save("GuardSweep");
  report.Add("hp,block,ms20,after2");
  foreach(int life in new[]{100,76,75,51,50,26,25,1})foreach(bool block in new[]{true,false}){
   Init();hero.hp=life;hero.posture=80;hero.move=block?Move.Block:Move.Idle;
   int when=0;float after=0;
   for(int n=1;n<=2400;n++){
    RecoverPosture(hero,1f/120);
    if(n==240)after=hero.posture;
    if(hero.posture<=60&&when==0)when=n;
   }
   Log($"{life},{block},{when*1000f/120:F2},{after:F3}");
  }
  Save("Recovery");
  report.Add("range,player,boss,spells,last,heavy,thrust,rush,series");
  foreach(float d in new[]{2.35f,2.36f,3.65f,3.66f})
  foreach(float h in new[]{74f,75f})foreach(float g in new[]{71f,72f,72.01f,73f})
  foreach(int spells in new[]{0,2,3})foreach(var prior in new[]{Move.Idle,Move.Heavy,Move.Flurry,Move.Rush,Move.Thrust}){
    Init();hero.posture=h;guard.posture=g;lastStrike=prior;
    if(h==74 && d==2.35f && spells==0 && prior==Move.Idle)Debug.Log($"BOUNDARY {guard.posture:R} cutoff={Limit(guard)*.72f:R} active={Cautious}");
    for(int j=0;j<spells;j++)RememberSpell();
    int[] counts=new int[4];
    for(int k=0;k<1000;k++){
      var m=PickStrike(d,(k+.5f)/1000);
      counts[m==Move.Heavy?0:m==Move.Thrust?1:m==Move.Rush?2:3]++;
    }
    Log($"{d:F2},{h},{g},{spells},{prior},{counts[0]},{counts[1]},{counts[2]},{counts[3]}");
  }
  Save("BossPolicy");Init();
  report.Add("hz,dtIntegratedStop,actualSubstepStop,proposedStop,bufferedStart,bufferedEnd");
  foreach(int hz in new[]{30,60,90,120,144}){
    float speed=4.6f,direct=0,integrated=0,dt=1f/hz;
    while(speed>0){
      float duration=Mathf.Min(dt,speed/54);
      integrated+=speed*duration-27*duration*duration;
      speed=Mathf.Max(0,speed-54*dt);direct+=speed*dt;
    }
    Init();hero.velocity=Vector3.forward*4.6f;
    for(int tick=0;tick<hz/3;tick++)AdvanceDuel(Vector3.zero,Vector3.forward,dt);
    float sub=hero.pos.z;
    int first=-1,last=-1;
    for(int n=1;n*dt<.49f;n++){
      Init();Queue(Move.Roll,Vector3.forward);
      for(int j=0;j<n;j++)AdvanceDuel(Vector3.zero,Vector3.forward,dt);
      Queue(Move.Light,Vector3.zero);
      for(int j=n;j*dt<.54f;j++)AdvanceDuel(Vector3.zero,Vector3.forward,dt);
      if(hero.move==Move.Light){if(first<0)first=n;last=n;}
    }
    Check(Mathf.Abs(integrated-4.6f*4.6f/108)<.0001f && first>0,"stop or buffer");
    Log($"{hz},{direct:F6},{sub:F6},{integrated:F6},{1000*first*dt:F2},{1000*last*dt:F2}");
  }
  Save("Braking");Init();
  report.Add("posture,bits,cutoffBits,actual,ratio");
  foreach(float value in new[]{71.99f,72f,72.00001f,72.01f}){
   guard.posture=value;
   float cut=Limit(guard)*.72f;
   Log($"{value:R},{System.BitConverter.SingleToInt32Bits(value)},{System.BitConverter.SingleToInt32Bits(cut)},{Cautious},{value/Limit(guard)>=.72f}");
  }
  Save("Boundary");
  report.Add("offset,value,thresholdDouble,direct,explicitFloat,bitsRoundTrip,crossProduct,control75,firstThrustSample");
  int bits=System.BitConverter.SingleToInt32Bits(72f);
  for(int step=-3;step<=3;step++){
   Init();
   guard.posture=System.BitConverter.Int32BitsToSingle(bits+step);
   hero.posture=System.BitConverter.Int32BitsToSingle(System.BitConverter.SingleToInt32Bits(75f)+step);
   bool control=Pressing;
   hero.posture=74;
   float limit=Limit(guard);
   double extended=(double)limit*(double).72f;
   float single=System.BitConverter.Int32BitsToSingle(System.BitConverter.SingleToInt32Bits(limit*.72f));
   bool cast=guard.posture>=(float)(limit*.72f);
   bool rounded=guard.posture>=single;
   bool scaled=guard.posture*100f>=limit*72f;
   int first=-1;
   for(int i=0;i<1000;i++)if(PickStrike(2f,(i+.5f)/1000)==Move.Thrust){first=i;break;}
   Check(rounded==(step>=0)&&scaled==rounded&&control==(step>=0),"precision controls");
   Log($"{step},{(double)guard.posture:F10},{extended:F10},{Cautious},{cast},{rounded},{scaled},{control},{first}");
  }
  Save("Precision");Init();
  report.Add("previous,angle,delayTicks,held,tap,defended,perfect,selfPressure,bossPressure");
  foreach(string prev in new[]{"success","miss","block"})
  foreach(int angle in new[]{0,65,66,180})
  foreach(int wait in new[]{1,8,12,16,24,48,61})
  foreach(bool hold in new[]{true,false})foreach(bool tap in new[]{true,false}){
    Init();blocking=true;parryTap=prev!="block";UpdateDefense(.001f);
    if(prev=="success")Check(Deflect(Vector3.back),"first");
    if(prev=="block")Check(Deflect(Vector3.back)&&guard.posture==0,"block");
    blocking=hold;
    for(int i=0;i<wait;i++){
     parryTap=tap&&i==0;
     UpdateDefense(1f/120);
    }
    float old=guard.posture;
    bool second=Deflect(Quaternion.Euler(0,angle,0)*Vector3.back);
    bool precise=guard.posture>old;
    Check(angle<66||!second,"angle");
    Log($"{prev},{angle},{wait},{hold},{tap},{second},{precise},{hero.posture:F2},{guard.posture:F2}");
  }
  Save("GuardHistory");Init();
  report.Add("degrees,delayTicks,protected,secondDefended,secondPerfect");
  foreach(int angle in new[]{0,64,65,66,90,180})foreach(int ticks in new[]{1,8,16,24,48}){
   Init();blocking=parryTap=true;UpdateDefense(.001f);
   bool first=Deflect(Vector3.back);
   for(int i=0;i<ticks;i++)UpdateDefense(1f/120);
   float before=guard.posture;
   bool second=Deflect(Quaternion.Euler(0,angle,0)*Vector3.back);
   Log($"{angle},{ticks},{first},{second},{guard.posture>before}");
  }
  Save("SecondContact");Init();
  MeasureBladeArc();Init();CheckRecovery();Init();ExportControllerRoute();Init();
 }
}
#endif
