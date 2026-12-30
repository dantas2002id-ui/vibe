#if UNITY_EDITOR
using UnityEngine;

public partial class Sanctuary {
    int trialMode;
    float trialClock,requestAt,rollAt,safeAt;
    bool trialRunning;
    int recoveryKind;
    bool heavyPending,missTrial;
    public bool BeginRecovery(int mode,int kind=0,bool miss=false){
        if(kind<0||kind>2)return false;
        if(onTrail || recording || sparring || mode<1 || mode>3 || (checking && trialMode==0))return false;
        recoveryKind=kind;heavyPending=false;missTrial=miss;
        trialMode=mode;checking=true;trialRunning=true;
        common=false;ResetFight();ResetDefense();
        hero.pos=Vector3.zero;guard.pos=Vector3.forward*(miss?6:1.95f);
        hero.Face(Vector3.forward);guard.Face(Vector3.back);
        hero.velocity=hero.momentum=hero.knock=Vector3.zero;
        guard.StartMove(Move.Stun);delay=99;freeze=0;pending=Move.Idle;stamina=100;
        combo=1;hero.StartMove(kind==1?Move.Heavy:Move.Light);
        trialClock=0;requestAt=rollAt=safeAt=-1;
        Pose(hero);Pose(guard);
        return true;
    }
    public void EndRecovery(){
        if(trialMode==0)return;
        trialRunning=false;checking=false;trialMode=0;
        ResetFight();ResetDefense();
    }
    public void RecoveryFrame(float dt,bool roll,bool draw){
        if(!trialRunning)return;
        trialClock+=dt;
        dt=Mathf.Min(dt,.06f);
        if(recoveryKind==2&&!heavyPending && trialClock>=.38f){
            heavyPending=true;
            if(requestAt<0)Queue(Move.Heavy,Vector3.zero);
        }
        if(roll && requestAt<0){
            requestAt=trialClock;
            Queue(Move.Roll,Vector3.right);
            if(trialMode==3 && (recoveryKind!=0 || hero.move==Move.Light))buffer=.21f;
        }
        ResearchStep(trialMode-1,Vector3.forward,dt);
        if(rollAt<0 && hero.move==Move.Roll)rollAt=trialClock;
        if(safeAt<0 && Safe)safeAt=trialClock;
        if(draw){
            DriftLights();UpdateBurst(dt);
            shake=Mathf.Max(0,shake-dt);sparkAge+=dt;UpdateSparks();
            Pose(hero);Pose(guard);ShowMagic();
        }
        if(trialClock>=(recoveryKind==0?1.45f:1.7f))trialRunning=false;
    }
    public string RecoveryText(){
        if(trialMode==0)return "";
        string Read(float t)=>t<0?"—":Mathf.RoundToInt(t*1000)+" ms";
        string name=trialMode==1?"Atual":trialMode==2?"Pausa corrigida":"Pausa corrigida + fila de 210 ms";
        string state=requestAt<0?(trialRunning?"Espaço para esquivar":"Sem comando"):
            rollAt<0?(trialRunning?"Aguardando recuperação":"Pedido expirou"):
            "Até rolar "+Read(rollAt-requestAt)+"    Até proteção "+Read(safeAt<0?-1:safeAt-requestAt);
        string scenario=recoveryKind==1?"Forte em curso":recoveryKind==2?"Leve + forte na fila":"Leve";
        return scenario+(missTrial?" · sem contato":" · com contato")+"\n"+name+"    Pedido "+Read(requestAt)+"\n"+state+"\n4 / 5 / 6  repetir     0  sair";
    }
    public void CheckHeavyControls(){
        int tests=0;
        foreach(int mode in new[]{1,2,3})foreach(int hz in new[]{30,60,120})
        foreach(int kind in new[]{1,2})foreach(bool miss in new[]{false,true})
        foreach(int press in kind==1?new[]{790,920,1050}:new[]{390,470,570}){
            var reference=ProtectionRun(mode-1,hz,3,kind==1,!miss,press,-1,null,"");
            if(!BeginRecovery(mode,kind,miss))throw new System.Exception("Heavy controls");
            for(int i=1;trialRunning;i++)RecoveryFrame(1f/hz,i*1000>=hz*press,false);
            if((rollAt<0)!=(reference.roll<0)||rollAt>=0&&Mathf.Abs(safeAt*1000-reference.firstTime)>.1f)
                throw new System.Exception($"Heavy mismatch {mode} {hz} {kind} {miss} {press} {rollAt} {reference.rollTime}");
            EndRecovery();tests++;
        }
        Debug.Log($"CONTROLS PASS {tests}");
    }
    void CheckRecovery(){
        var rows=new System.Collections.Generic.List<string>{"mode,hz,press,request,roll,safe"};
        foreach(int mode in new[]{1,2,3})foreach(int hz in new[]{30,60,90,120,144,240})
        for(int press=300;press<=600;press+=5){
            if(!BeginRecovery(mode))throw new System.Exception("Recovery fixture");
            for(int i=1;trialRunning;i++)RecoveryFrame(1f/hz,i*1000>=hz*press,false);
            if(requestAt<0 || (rollAt>=0 && (safeAt<rollAt || rollAt<requestAt)))throw new System.Exception("Recovery order");
            rows.Add(System.FormattableString.Invariant($"{mode},{hz},{press},{requestAt:F6},{rollAt:F6},{safeAt:F6}"));
        }
        EndRecovery();
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/RollRecovery.csv",rows);
    }
}
#endif
