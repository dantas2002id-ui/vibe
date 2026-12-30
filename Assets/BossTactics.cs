using UnityEngine;

public partial class Sanctuary
{
    const int MaxHeroLife=100;
    const float PunishContact=.705f;
    Move lastStrike,plannedStrike;
    float planLife;
    bool Pressing=>!common&&hero.posture>=Limit(hero)*.75f&&hero.move!=Move.Stun;
    bool Cautious=>!common&&guard.posture>=Limit(guard)*.72f;

    // Pick at a decision point, then keep the intention while closing distance.
    Move PickStrike(float distance,float sample){
        bool close=distance<=2.35f, far=distance>3.65f;
        float cut=close?38:far?4:12;
        float thrust=close?19:far?28:46;
        float rush=close?0:far?62:24;
        float series=close?32:far?6:18;
        if(!close) rush*=1+2.7f*MagePressure;
        if(Pressing){
            series*=2.15f; rush*=1.65f;
            if(!close) thrust*=1.3f;
        }
        if(Cautious){
            thrust*=1.9f; rush*=.52f; series*=.55f;
        }
        if(lastStrike==Move.Heavy) cut*=.18f;
        if(lastStrike==Move.Thrust) thrust*=.18f;
        if(lastStrike==Move.Rush) rush*=.14f;
        if(lastStrike==Move.Flurry) series*=.14f;
        float pick=sample*(cut+thrust+rush+series);
        if(pick<cut) return Move.Heavy;
        if(pick<cut+thrust) return Move.Thrust;
        return pick<cut+thrust+rush?Move.Rush:Move.Flurry;
    }
    void Approach(Vector3 diff,float dt){
        float distance=diff.magnitude;
#if UNITY_EDITOR
        if(encounter!=null)ReviewClosing(distance,dt);
#endif
        planLife-=dt;
        if(common) plannedStrike=lastStrike==Move.Heavy?Move.Thrust:Move.Heavy;
        else if(plannedStrike==Move.Idle||planLife<=0||(distance<=2.35f&&plannedStrike==Move.Rush)){
            plannedStrike=PickStrike(distance,(float)tactics.NextDouble());
            planLife=.58f;
        }
        float range=plannedStrike==Move.Rush?5.68f:plannedStrike==Move.Thrust?3.65f:plannedStrike==Move.Flurry?2.08f:2.35f;
#if UNITY_EDITOR
        if(encounter!=null)range=EncounterRange(range);
#endif
        if(distance>range){
            Walk(guard,diff.normalized*PursuitSpeed,dt);
        }else if(Vector3.Dot(guard.root.forward,diff.normalized)>.97f){
            BeginStrike(plannedStrike);
        }
    }
    void BeginStrike(Move move){
#if UNITY_EDITOR
        if(encounter!=null)RecordOpening(move);
#endif
        if(measuring) attacks++;
        PrepareStrike();
        if(!common)trollLeft=!trollLeft;
        pulse=0;
        lastStrike=move;
        plannedStrike=Move.Idle;
        guard.StartMove(move);
    }
    void TryPunish(){
        if(common||End||guard.move==Move.Stun) return;
        guard.Face(hero.pos-guard.pos);
        Pose(guard);
        guard.StartMove(Move.Punish);
        guard.stepTravel=Mathf.Clamp(Vector3.Distance(hero.pos,guard.pos)-1.35f,0,2.55f);
        plannedStrike=Move.Idle;
        guard.knock=Vector3.zero;
    }
    void Punish(float dt){
        // Commit to the initial line. Neither the approach nor the fists tracks a roll.
        float t=guard.age;
        Vector3 axis=guard.root.forward;
        float progress=Ease((t-.09f)/.34f)-Ease((t-dt-.09f)/.34f);
        float gap=Vector3.Dot(hero.pos-guard.pos,axis)-1.35f;
        guard.pos+=axis*Mathf.Min(guard.stepTravel*progress,Mathf.Max(0,gap));
        if(t>=PunishContact&&!guard.hit){
            guard.hit=true;
            Vector3 offset=hero.pos-guard.pos;
            float depth=Vector3.Dot(axis,offset);
            if(!Safe&&depth>0&&depth<2.48f&&(offset-axis*depth).sqrMagnitude<.81f){
                hero.hp=Mathf.Max(0,hero.hp-Mathf.RoundToInt(MaxHeroLife*.8f));
                hero.posture=0; pending=Move.Idle; leftDown=false;
                hero.StartMove(Move.Hurt);
                Impact(guard,hero,axis);
                feedback="EXECUÇÃO"; feedbackTime=.65f;
            }
        }
        if(t>1.61f){
            guard.StartMove(Move.Idle);
            PlanPause(false);
        }
    }
}
