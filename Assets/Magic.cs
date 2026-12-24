using UnityEngine;

public partial class Sanctuary
{
    float iceCooldown,rayCooldown,chill,flight,beamLife;
    Vector3 dartDirection;
    Transform dart,beam,frost,chargeOrb;
    static bool IsSpell(Move m)=>m==Move.Ice||m==Move.RayCast;
    static float Windup(Move m)=>m==Move.Ice?.19f:.32f;
    bool Ready(Move m)=>m==Move.Ice?iceCooldown<=0:m!=Move.RayCast||rayCooldown<=0;
    void InitMagic(){
        dart=Node(transform,"Dardo de gelo",Vector3.zero);
        for(int i=0;i<9;i++){
            float width=.31f-.022f*Mathf.Abs(4-i)*2;
            Box(dart,V(0,0,.44f-i*.11f),V(width,width,.13f),i<4?"+edffff":"+45cfff",0).localRotation=Quaternion.Euler(0,0,45);
        }
        for(int i=0;i<16;i++){
            float a=i*2.4f;
            Box(dart,V(.17f*Mathf.Sin(a),.17f*Mathf.Cos(a),-.32f-i*.078f),V(.045f,.045f,.28f),i%2==0?"+7cffff":"+498fff");
        }
        beam=Node(transform,"Raio místico",Vector3.zero);
        Box(beam,V(0,0,.5f),V(.122f,.122f,1),"+ff1b37");
        Box(beam,V(0,.06f,.5f),V(.064f,.04f,1),"+fff0df");
        for(int i=0;i<48;i++){
            float a=i*.41f;
            float r=.13f+.08f*Mathf.Sin(i*.8f);
            for(int sign=-1;sign<=1;sign+=2)
                Box(beam,V(sign*r*Mathf.Cos(a),sign*r*Mathf.Sin(a),(i+.5f)/48),V(.055f,.055f,.026f),sign>0?"+ff2037":"+ff5653");
        }
        frost=Node(guard.root,"Geada",Vector3.zero);
        for(int i=0;i<12;i++)
            Box(frost,Dir(i*30)*.46f+Vector3.up*.14f,V(.088f,.19f+(i%3)*.12f,.09f),i%2==0?"+6eeeff":"+bedfff",i*30);
        chargeOrb=Box(transform,Vector3.zero,Vector3.one,"+ffffff");
    }
    void ClearMagic(){
        flight=beamLife=chill=0;
        foreach(var item in new[]{dart,beam,frost,chargeOrb}) item.gameObject.SetActive(false);
    }
    void ResetMagic(){iceCooldown=rayCooldown=0; ClearMagic();}
    Vector3 Palm {
        get {
            bool ice=hero.move==Move.Ice;
            float u=hero.age/Windup(hero.move);
            float reach=Ease((u-.51f)/.49f);
            Vector3 draw=ice?V(-.48f,1.15f,.14f):V(-.58f,1.63f,-.12f);
            return hero.root.TransformPoint(Vector3.Lerp(draw,V(-.19f,1.38f,.81f),reach));
        }
    }
    void ShowMagic(){
        if(End){ClearMagic();return;}
        bool charging=IsSpell(hero.move)&&!hero.hit;
        chargeOrb.gameObject.SetActive(charging);
        if(charging){
            chargeOrb.position=Palm;
            chargeOrb.localScale=Vector3.one*(.09f+.26f*Ease(hero.age/Windup(hero.move)));
            chargeOrb.rotation=Quaternion.Euler(45,Time.time*360,45);
            chargeOrb.GetComponent<Renderer>().sharedMaterial=Paint(hero.move==Move.Ice?"+72ffff":"+ff2846");
        }
        dart.gameObject.SetActive(flight>0);
        beam.gameObject.SetActive(beamLife>0);
        frost.gameObject.SetActive(chill>0);
    }
    void Cast(Fighter f){
        float t=f.age-Windup(f.move);
        if(t>=0&&!f.hit){
            f.hit=true;
            RememberSpell();
            Vector3 origin=Palm;
            Vector3 target=guard.pos+Vector3.up*1.5f;
            Vector3 dir=locked?(castTarget-origin).normalized:(f.root.forward*5.5f+f.root.right*.19f).normalized;
            if(f.move==Move.Ice){
                iceCooldown=2.4f;
                flight=1.35f;
                dartDirection=dir;
                dart.SetPositionAndRotation(origin,Quaternion.LookRotation(dir));
            }else{
                rayCooldown=4;
                float projection=Vector3.Dot(target-origin,dir);
                bool hit=projection>=0&&projection<=16&&(origin+dir*projection-target).sqrMagnitude<.64f;
                beam.SetPositionAndRotation(origin,Quaternion.LookRotation(dir));
                beam.localScale=V(1,1,hit?projection:16);
                beamLife=.24f;
                if(hit) MagicHit(false,dir);
            }
        }
        if(t>=(f.move==Move.Ice?.25f:.39f)) f.StartMove(Move.Idle);
    }
    void MagicHit(bool ice,Vector3 dir){
        guard.hp=Mathf.Max(0,guard.hp-(ice?18:32));
        guard.recoil=1; guard.knock=dir*(ice?2:11);
        if(ice) chill=1.8f;
        shake=ice?.05f:.11f;
        if(guard.hp==0) guard.StartMove(Move.Hurt);
        else Pressure(guard,ice?8:15,false);
    }
    void AdvanceMagic(float dt){
        iceCooldown-=dt; rayCooldown-=dt; chill-=dt;
        if(beamLife>0){
            beamLife-=dt;
            float width=Ease(beamLife/.13f);
            beam.localScale=V(width,width,beam.localScale.z);
            beam.Rotate(0,0,dt*540);
        }
        if(flight<=0) return;
        flight-=dt;
        dart.position+=dartDirection*(dt*13);
        dart.Rotate(0,0,dt*620);
        if((dart.position-guard.pos-Vector3.up*1.5f).sqrMagnitude<.55f){
            flight=0; MagicHit(true,dartDirection);
            if(End) ClearMagic();
        }
    }
}
