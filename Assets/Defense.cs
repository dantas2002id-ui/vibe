using UnityEngine;

public partial class Sanctuary
{
    const float HeavyHold=.26f, ParryWindow=.16f;
    bool leftDown,blocking,parryTap;
    float heldTime,parryTime,parryLock,feedbackTime;
    string feedback;
    int mistimed;
    void ResetDefense(){
        leftDown=blocking=parryTap=false;
        mistimed=0;
        heldTime=parryTime=parryLock=feedbackTime=0;
    }
    void MouseActions(bool leftPress,bool leftHeld,bool rightPress,bool rightHeld,float dt){
        blocking=rightHeld;
        if(rightPress){
            leftDown=false;
            pending=Move.Idle;
            parryTap=true;
        }
        if(leftPress&&!rightPress){leftDown=true;heldTime=0;}
        if(!leftDown) return;
        if(!leftPress) heldTime+=dt;
        // Resolve once per physical press, even if held through recovery.
        if(heldTime>=HeavyHold) Queue(Move.Heavy,Vector3.zero);
        else if(!leftHeld) Queue(Move.Light,Vector3.zero);
    }
    void UpdateDefense(float dt){
        feedbackTime-=dt; parryLock-=dt; parryTime-=dt;
        bool tap=parryTap; parryTap=false;
        bool available=hero.move==Move.Idle||hero.move==Move.Block;
#if UNITY_EDITOR
        if(repeatProbe)RepeatClock(tap,available);
        else
#endif
        if(tap&&available){
            mistimed=parryLock>0?Mathf.Min(3,mistimed+1):0;
            parryTime=ParryWindow*Mathf.Pow(.60f,mistimed);
            parryLock=.5f;
        }
#if UNITY_EDITOR
        if(deadlineProbe&&available)parryTime=deadlineTicks/(float)ChronoSecond;
#endif
        if(!available){parryTime=0;return;}
        if(pending!=Move.Idle||leftDown||(!blocking&&parryTime<=0)){
            parryTime=0;
            if(hero.move==Move.Block) hero.StartMove(Move.Idle);
        }else if(hero.move==Move.Idle){
            combo=0; chainTime=0;
            Vector3 drift=hero.velocity;
            hero.StartMove(Move.Block);
            hero.velocity=drift;
        }
    }
    bool Deflect(Vector3 incoming){
        if(hero.move!=Move.Block||Vector3.Dot(hero.root.forward,-incoming)<.42f) return false;
        bool perfect=parryTime>0;
#if UNITY_EDITOR
        if(encounter!=null)encounter.defense=perfect?2:1;
#endif
        float amount=IncomingPressure();
        bool broken=Pressure(hero,perfect?amount*.19f:amount,perfect);
        if(perfect){
            parryTime=parryLock=0; mistimed=0;
#if UNITY_EDITOR
            if(repeatProbe)repeatLock=repeatExpiry=0;
#endif
            guard.knock=-incoming*1.9f;
            broken=Pressure(guard,amount*.83f,false);
        }else{
            hero.knock=incoming*(broken?7:2.2f);
            hero.recoil=.48f;
        }
        if(!broken){
            feedback=perfect?"PARRY":"BLOQUEIO";
            feedbackTime=perfect?.39f:.28f;
        }
        Clash(perfect);
        return true;
    }
}


