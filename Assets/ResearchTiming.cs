#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections.Generic;

public partial class ResearchArena {
    Sanctuary timing;
    InputAction button;
    readonly Queue<(double at,bool down)> edges=new();
    readonly List<(float dt,int begin,int end)> intervals=new();
    readonly List<(float offset,bool down)> recorded=new();
    double previousTime;
    bool ordered,held,replaying;
    int cursor;
    string outcome,original;
    float elapsedTime;

    void Edge(InputAction.CallbackContext ctx){
        if(timing&&!replaying&&outcome==null)edges.Enqueue((ctx.time,ctx.performed));
    }
    void StopTiming(){
        if(timing)timing.EndTiming();
        timing=null;
        if(button!=null){
            button.performed-=Edge;button.canceled-=Edge;
            button.Disable();button.Dispose();button=null;
        }
        intervals.Clear();recorded.Clear();edges.Clear();
    }
    void DrawTiming(){
        GUI.depth=-101;
        float width=Mathf.Min(Screen.width-10,600);
        string mode=ordered?"Ordem dos eventos":"Início do quadro";
        string first=replaying?"Primeira tentativa · "+original+"     ":"";
        GUI.Box(new Rect((Screen.width-width)*.5f,Screen.height*.68f,width,86),
            mode+"\n"+first+(outcome??"Defenda com o botão direito")+"\n1 quadro    2 ordem    3 comparar última tentativa    0 sair");
    }
    void RestartTiming(bool chronological,bool compare){
        ordered=chronological;replaying=compare;
        if(compare)original=outcome;
        else{original=null;intervals.Clear();recorded.Clear();}
        previousTime=InputState.currentTime;
        held=false;outcome=null;cursor=0;elapsedTime=0;edges.Clear();
    }
    bool TimingControls(Keyboard k,bool other){
        if(other||k.digit0Key.wasPressedThisFrame){
            if(timing)StopTiming();
            return false;
        }
        bool begin=k.digit1Key.wasPressedThisFrame||k.digit2Key.wasPressedThisFrame;
        bool replay=k.digit3Key.wasPressedThisFrame&&timing&&!replaying&&outcome!=null;
        if(begin||replay){
            if(trial){trial.EndRecovery();trial=null;}
            var game=Object.FindAnyObjectByType<Sanctuary>();
            if(!game||!game.StartTiming())return false;
            timing=game;
            RestartTiming(replay?!ordered:k.digit2Key.wasPressedThisFrame,replay);
            if(button==null){
                button=new InputAction(type:InputActionType.Button,binding:"<Mouse>/rightButton");
                button.performed+=Edge;button.canceled+=Edge;button.Enable();
            }
            timing.ShowTiming();
            return true;
        }
        if(!timing)return false;
        if(outcome!=null)return true;
        if(!replaying){
            double now=InputState.currentTime;
            float dt=Mathf.Clamp((float)(now-previousTime),0,.06f);
            if(dt<=0)return true;
            int first=recorded.Count;
            while(edges.Count>0&&edges.Peek().at<=now){
                var e=edges.Dequeue();
                recorded.Add((Mathf.Clamp((float)(e.at-previousTime),0,dt),e.down));
            }
            intervals.Add((dt,first,recorded.Count));
            previousTime=now;
        }
        if(cursor<intervals.Count)RunInterval();
        else outcome="Sem contato na gravação";
        timing.ShowTiming();
        return true;
    }
    void RunInterval(){
        var frame=intervals[cursor++];
        float prior=0;
        for(int i=frame.begin;i<frame.end;i++){
            var e=recorded[i];
            float at=ordered?Mathf.Max(prior,e.offset):0;
            if(at>prior)outcome=timing.StepTiming(at-prior,held);
            if(outcome!=null)return;
            prior=at;
            held=e.down;
            timing.TimingInput(held);
        }
        if(frame.dt>prior)outcome=timing.StepTiming(frame.dt-prior,held);
        elapsedTime+=frame.dt;
        if(outcome==null&&elapsedTime>1.2f)outcome="Sem contato";
    }
    public void CheckTiming(Sanctuary game){
        timing=game;
        int total=0;
        foreach(int hz in new[]{30,60,120})foreach(int press in new[]{-1,570,770,832})
        foreach(bool hold in new[]{false,true}){
            if(!game.StartTiming())throw new System.Exception("Timing start");
            RestartTiming(false,false);
            for(int i=0;i<hz&&outcome==null;i++){
                int begin=recorded.Count;
                if(press>=0){
                    if(press*hz>=i*1000&&press*hz<(i+1)*1000)recorded.Add((press*.001f-(float)i/hz,true));
                    if(!hold&&(press+12)*hz>=i*1000&&(press+12)*hz<(i+1)*1000)
                        recorded.Add(((press+12)*.001f-(float)i/hz,false));
                }
                intervals.Add((1f/hz,begin,recorded.Count));
                RunInterval();
            }
            if(!game.StartTiming())throw new System.Exception("Timing replay start");
            RestartTiming(true,true);
            while(cursor<intervals.Count&&outcome==null)RunInterval();
            string expected=press==770?"PARRY":press==570&&hold?"BLOQUEIO":"DANO";
            if(outcome!=expected)throw new System.Exception($"Timing {hz} {press} {hold} {outcome}");
            if(press==832&&hz==30&&original!="PARRY")throw new System.Exception("Late frame");
            total++;
        }
        StopTiming();
        Debug.Log($"TIMING PASS {total}");
    }
}
public partial class Sanctuary {
    bool timingActive;
    public bool StartTiming(){
        if(onTrail||recording||sparring||(checking&&!timingActive))return false;
        checking=timingActive=true;common=false;ResetFight();ResetDefense();
        hero.pos=Vector3.zero;guard.pos=Vector3.forward*1.45f;
        hero.Face(Vector3.forward);guard.Face(Vector3.back);
        hero.StartMove(Move.Idle);guard.StartMove(Move.Heavy);
        hero.velocity=hero.momentum=hero.knock=Vector3.zero;
        guard.velocity=guard.momentum=guard.knock=Vector3.zero;
        delay=99;
        return true;
    }
    public void TimingInput(bool down)=>MouseActions(false,false,down,down,0);
    public string StepTiming(float dt,bool held){
        MouseActions(false,false,false,held,dt);
        AdvanceDuel(Vector3.zero,Vector3.forward,dt);
        if(!guard.hit)return null;
        return hero.hp<MaxHeroLife?"DANO":guard.posture>0?"PARRY":"BLOQUEIO";
    }
    public void ShowTiming(){Pose(hero);Pose(guard);ShowMagic();}
    public void EndTiming(){
        if(!timingActive)return;
        checking=timingActive=false;ResetFight();ResetDefense();
    }
}
#endif
