using UnityEngine;

public partial class Sanctuary
{
    float reactionWait,blockDuration;
    bool considered,enemyParry;
    Vector3 sidestep,castTarget;
    System.Random tactics=new System.Random();

    float responseTime,parryBeat,stepSign,planAt;
    bool planGuard,coverWindup,coverReturn;
    float counterTime;
    void PrepareStrike(){
        // This choice is locked in before the swing, regardless of what the player does.
        coverWindup=tactics.NextDouble()<(common?.79:.82);
        coverReturn=tactics.NextDouble()<.68;
        counterTime=tactics.NextDouble()<.67?Range(.09f,.31f):-1;
    }
    bool Covered(){
        if(!guard.attacking) return false;
        var strike=Stats(guard);
        if(guard.move==Move.Flurry&&pulse!=0) return false;
        return (coverWindup&&guard.age<strike.wind-.245f)||
            (coverReturn&&guard.age>strike.wind+strike.active+.29f);
    }
    float CounterWindow=>common?.10f:.086f;
    bool Countering()=>guard.move==Move.Block?
        enemyParry&&Mathf.Abs(guard.age-parryBeat)<CounterWindow:
        Covered()&&Mathf.Abs(guard.age-counterTime)<CounterWindow;
    float Range(float min,float max)=>Mathf.Lerp(min,max,(float)tactics.NextDouble());

    // Choose a stance at the end of a move, independently of the next player input.
    void PlanPause(bool opening){
        delay=opening?1.4f:Pressing?Range(.19f,.38f):Cautious?Range(.68f,1.06f):Range(.48f,.94f);
        if(!common&&!opening&&!Cautious)delay*=.75f;
        if(!opening&&Vector3.Distance(hero.pos,guard.pos)>3.2f)
            delay*=1-.55f*MagePressure;
        stepSign=tactics.Next(2)==0?-1:1;
        planGuard=tactics.NextDouble()<(common?.81:Pressing?.18:Cautious?.83:.53);
        planAt=opening?.82f:delay-Range(.09f,.18f);
    }
    void Think(Vector3 toHero,float dt){
        if(delay>.82f||toHero.magnitude>4.45f) return;
        if(MagePressure>0&&toHero.magnitude>3.2f){
            Walk(guard,toHero.normalized*PursuitSpeed,dt);
            return;
        }
        if(planGuard&&delay<=planAt&&delay>.16f){
            planGuard=false;
            RaiseGuard(common?Range(.62f,.93f):Range(.37f,.64f),tactics.NextDouble()<(common?.71:.74));
            parryBeat=Range(.1f,blockDuration-.1f);
        }else Circle(toHero,dt);
    }
    void Circle(Vector3 toHero,float dt){
        Vector3 side=Vector3.Cross(Vector3.up,toHero.normalized)*stepSign;
        float advance=Mathf.Clamp((toHero.magnitude-2.1f)*.78f,-.62f,.8f);
        Vector3 desired=side*.69f+toHero.normalized*advance;
        if(guard.pos.magnitude>6.35f) desired-=guard.pos.normalized*.85f;
        Walk(guard,desired*(chill>0?.5f:1),dt);
    }
    void RaiseGuard(float seconds,bool parry){
        blockDuration=seconds;
        enemyParry=parry;
        parryBeat=Range(.055f,.155f);
        if(measuring) tries++;
        guard.StartMove(Move.Block);
        reactionWait=Range(.75f,1.08f);
    }

    void ConsiderDefense(Vector3 toHero,float dt){
        reactionWait-=dt;
        if(considered||hero.hit||(!hero.attacking&&!IsSpell(hero.move))) return;
        // Observe an animation after a variable delay. Committed attacks cannot be cancelled.
        if(hero.age<responseTime) return;
        considered=true;
        bool leaveGuard=guard.move==Move.Block&&guard.age>.2f&&IsSpell(hero.move)&&MagePressure>0;
        if((guard.move!=Move.Idle&&!leaveGuard)||(!leaveGuard&&reactionWait>0)||delay>.72f||
           Vector3.Dot(guard.root.forward,toHero.normalized)<.42f) return;
        ChooseResponse(toHero,(float)tactics.NextDouble());
    }
    void ChooseResponse(Vector3 toHero,float chance){
        if(IsSpell(hero.move)){
            if(chance>=DodgeChance||toHero.magnitude<1.8f||chill>0) return;
            Vector3 side=Vector3.Cross(Vector3.up,toHero.normalized);
            if(Vector3.Dot(guard.pos,side)>0) side=-side;
            sidestep=side*1.92f+toHero.normalized*(MagePressure*Mathf.Clamp(toHero.magnitude-2,0,1.32f));
            if((guard.pos+sidestep).magnitude>DuelRadius) sidestep-=guard.pos.normalized*.6f;
            guard.StartMove(Move.Sidestep);
            reactionWait=2.8f-1.58f*MagePressure;
            return;
        }
        if(toHero.magnitude>3.15f||chance>=(common?.71f:.81f)) return;
        RaiseGuard(Range(.39f,.68f),chance<(common?.22f:.27f));
    }
    void FinishResponse(float dt){
        bool dodge=guard.move==Move.Sidestep;
        if(dodge){
            guard.pos+=sidestep*(Ease(guard.age/.305f)-Ease((guard.age-dt)/.305f));
            Turn(guard,hero.pos-guard.pos,dt);
        }
        else{
            Vector3 toHero=hero.pos-guard.pos;
            Turn(guard,toHero,dt);
            Circle(toHero,dt);
        }
        if(guard.age>=(dodge?.43f:blockDuration)){
            guard.StartMove(Move.Idle);
            guard.velocity=Vector3.zero;
            planGuard=false;
            delay=dodge&&MagePressure>0?.055f:Pressing?.08f:Range(.13f,.31f);
        }
    }
    bool EnemyDefense(Vector3 incoming){
        if((guard.move!=Move.Block&&!Covered())||Vector3.Dot(guard.root.forward,-incoming)<.42f) return false;
        bool parried=Countering();
        if(measuring){if(parried)counters++;else blocks++;}
        bool broken=Pressure(guard,WeaponPressure()*(parried?.22f:1),parried);
        if(parried){
            broken=Pressure(hero,24,false);
            if(!broken) hero.StartMove(Move.Hurt);
            hero.knock=-incoming*4;
            pending=Move.Idle; combo=0; chainTime=0; leftDown=false;
        }else guard.knock=incoming*1.5f;
        if(!broken){
            feedback=parried?"ATAQUE APARADO":"ATAQUE BLOQUEADO";
            feedbackTime=.43f;
        }
        Clash(parried);
        return true;
    }
}
