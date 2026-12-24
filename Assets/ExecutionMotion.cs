using UnityEngine;

public partial class Sanctuary
{
    const float PlayerContact=.38f;
    readonly Transform[] debris=new Transform[22];
    float burstAge,fallAge;
    Vector3 groundHit,fallDirection;
    bool lethalFinish;
    bool ShowingFinish=>End&&lethalFinish&&fallAge<.96f;
    void InitBurst(){
        for(int i=0;i<debris.Length;i++)
            debris[i]=Box(transform,Vector3.zero,Vector3.one,i%3==0?"+ffce71":i%2==0?"a08054":"6e5e46");
    }
    void ResetImpact(){
        burstAge=1; fallAge=0; lethalFinish=false;
        UpdateBurst(0);
    }
    void ExecutionImpact(Fighter victim,Vector3 direction){
        freeze=.137f;
        shake=.17f;
        force=1.95f;
        burstAge=0;
        groundHit=victim.pos;
        fallDirection=direction;
        lethalFinish=victim.hp<=0;
        fallAge=0;
        UpdateBurst(0);
    }
    void UpdateBurst(float dt){
        if(burstAge>1) return;
        burstAge+=dt;
        for(int i=0;i<debris.Length;i++){
            float t=burstAge/(.32f+(i%6)*.049f);
            var bit=debris[i];
            if(t>=1){
                if(bit.gameObject.activeSelf) bit.gameObject.SetActive(false);
                continue;
            }
            bit.gameObject.SetActive(true);
            Vector3 dir=Dir(i*137.51f);
            bit.position=groundHit+dir*(.26f+(1-(1-t)*(1-t))*(.83f+.21f*(i%5)))+
                Vector3.up*(.05f+4*t*(1-t)*(.19f+.1f*(i%5)));
            bit.localRotation=Quaternion.Euler(430*t,i*137.51f,180*t);
            bit.localScale=V(.09f,.07f,.19f)*(1-t);
        }
    }
    // Damage is final. Only the finishing poses advance until the end overlay appears.
    void FinishFall(float dt){
        if(!ShowingFinish) return;
        float pause=Mathf.Min(freeze,dt);
        freeze-=pause; dt-=pause;
        fallAge+=dt;
        Fighter loser=hero.hp==0?hero:guard;
        Fighter winner=loser==hero?guard:hero;
        winner.age+=dt;
        float travel=Ease(fallAge/.39f)-Ease((fallAge-dt)/.39f);
        loser.pos+=fallDirection*travel*.66f;
    }
    void FallPose(Fighter f){
        float collapse=Ease((fallAge-.035f)/.48f);
        float recoil=Ease(fallAge/.1f)*(1-collapse);
        Quaternion prone=Quaternion.LookRotation(-fallDirection)*Quaternion.Euler(-90,0,0);
        f.body.localRotation=Quaternion.Slerp(f.fromTorso,Quaternion.Inverse(f.root.rotation)*prone,collapse)
            *Quaternion.Euler(-22*recoil,0,0);
        f.body.localPosition=Vector3.Lerp(f.fromHip,Vector3.up*.26f,collapse)+Vector3.up*.08f*recoil;
        f.arm.localRotation=Quaternion.Slerp(f.fromSword,Quaternion.Euler(0,90,0),collapse);
        f.arm.localPosition=Vector3.Lerp(f.fromHand,V(.36f,.83f,-.08f),collapse);
    }
}


