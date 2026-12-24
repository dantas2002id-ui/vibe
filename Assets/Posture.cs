using UnityEngine;

public partial class Sanctuary
{
    int pulse;
    bool common;
    int EnemyLife=>common?164:360;
    float Limit(Fighter f)=>f==guard&&common?52:100;
    bool CanExecute=>guard.move==Move.Stun&&guard.hp>0&&Vector3.Distance(hero.pos,guard.pos)<=3.25f;
    float WeaponPressure()=>hero.move==Move.Heavy?32:Finisher(hero)?26:16;
    float IncomingPressure(){
        float value=guard.move==Move.Rush?46:guard.move==Move.Flurry?(pulse==3?31:20):guard.move==Move.Thrust?27:36;
        return value*(common?.7f:1);
    }
    float EnemyHealthRatio=>Mathf.Clamp01((float)guard.hp/EnemyLife);
    void RecoverPosture(Fighter f,float dt){
        f.quiet+=dt;
        bool defending=f.move==Move.Block;
        if(f.move!=Move.Idle&&!defending) return;
        if(f.quiet<(defending?.48f:1.1f)) return;
        float fraction=(float)f.hp/(f==guard?EnemyLife:MaxHeroLife);
        float factor=fraction>.75f?1:fraction>.5f?.68f:fraction>.25f?.37f:.14f;
        f.posture=Mathf.Max(0,f.posture-dt*.8f*factor*(defending?29:14));
    }
    bool Pressure(Fighter f,float amount,bool protectedByParry){
        if(f.move==Move.Stun) return true;
        f.quiet=0;
        f.posture=Mathf.Min(Limit(f),f.posture+amount);
        if(f.posture<Limit(f)||protectedByParry) return false;
        f.StartMove(Move.Stun);
        feedback=f==hero?"POSTURA QUEBRADA":"POSTURA ROMPIDA";
        feedbackTime=.55f;
        if(f==hero){pending=Move.Idle; leftDown=false; combo=0; parryTime=0; TryPunish();}
        return true;
    }
    void Clash(bool perfect){
        sparkAge=0; force=perfect?1.65f:.78f;
        contact=hero.pos+Vector3.up*1.24f+hero.root.forward*.67f;
        freeze=perfect?.079f:.038f;
        shake=perfect?.11f:.05f;
        UpdateSparks();
    }
}






