using UnityEngine;

public partial class Sanctuary
{
    readonly Transform[] sparks=new Transform[14];
    Vector3 contact;
    float sparkAge,force;
    void InitSparks(){
        for(int i=0;i<sparks.Length;i++)
            sparks[i]=Box(transform,Vector3.zero,Vector3.one,i%3==0?"+fffde0":"+ffac42");
    }
    void Impact(Fighter attacker,Fighter victim,Vector3 direction){
        bool finish=Finisher(attacker)||attacker.move==Move.Punish;
        bool knuckles=attacker==guard&&!common;
        bool heavy=attacker.move==Move.Heavy||knuckles&&(attacker.move==Move.Rush||attacker.move==Move.Flurry&&pulse==3);
        force=finish?1.55f:heavy?1.25f:.85f;
        freeze=finish?.094f:heavy?.077f:.042f;
        shake=finish?.155f:heavy?.13f:.074f;
        victim.recoil=1;
        victim.knock=direction*(finish?9:heavy?6:3.6f);
        sparkAge=0;
        contact=victim.pos+Vector3.up*(victim==guard?1.3f:.95f)-direction*.37f;
        if(knuckles&&!finish)contact=attacker.move==Move.Heavy?groundHit+Vector3.up*.11f:attacker.gloves[SwingSide<0?0:1].position;
        if(attacker.move==Move.Execute||attacker.move==Move.Punish) ExecutionImpact(victim,direction);
        UpdateSparks();
    }
    void UpdateSparks(){
        for(int i=0;i<sparks.Length;i++){
            var part=sparks[i];
            float t=sparkAge/(.15f+.035f*(i%4));
            if(t>=1){if(part.gameObject.activeSelf) part.gameObject.SetActive(false);continue;}
            part.gameObject.SetActive(true);
            float a=i*2.4f;
            Vector3 axis=cam.transform.right*Mathf.Cos(a)+cam.transform.up*Mathf.Sin(a);
            part.position=contact+axis*((force>1.8f?.49f:.13f)+force*(.61f+.21f*(i%3))*Ease(t))-Vector3.up*t*t*.27f;
            part.rotation=Quaternion.LookRotation(axis,cam.transform.forward);
            part.localScale=V(.065f,.065f,.33f*force)*(1-t);
        }
    }
    void Pose(Fighter f){
        bool boss=f==guard;
        Vector3 gait=f.velocity+f.momentum*Mathf.Clamp01(1-f.age/.13f);
        float speed=Mathf.Clamp01(gait.magnitude/(boss?2.12f:4.6f));
        bool trail=onTrail&&!boss;
        float stride=Mathf.Sin(f.step)*speed;
        if(trail)stride=Mathf.Sin(f.step)*Mathf.Sqrt(speed)*(1-air);
        float beat=Mathf.Cos(f.step*2)*speed;
        float travel=Vector3.Dot(gait,f.root.forward)/4.6f;
        float lateral=Vector3.Dot(gait,f.root.right)/4.6f;
        float breath=Mathf.Sin(Time.time*3.7f)*.023f;
        float yaw=(boss?-25:25)*(1-.64f*speed)-13*stride+breath*72;
        float pitch=11*travel+beat*2+breath*46, height=breath*(1-speed)-.043f*speed-.037f*beat;
        float transfer=0;
        float bladeYaw=(boss?55:-39)+stride*6, bladePitch=(boss?-31:-24)+stride*6;
        Vector3 hand=V(.092f,.913f+.05f*stride+.025f*beat,.16f+.065f*stride);
        {
            float lag=Mathf.Cos(f.step)*speed;
            float running=Running(f);
            float opposite=stride*Mathf.Clamp(travel,-1,1);
            yaw+=stride*9+opposite*14+lag*4+breath*(boss?38:90)-9*running;
            bladeYaw+=running*(74+10*lag);
            bladePitch+=running*(30-5*stride-12*Mathf.Max(0,travel));
            hand=Vector3.Lerp(hand,V(.254f,.901f+.047f*lag,.012f-.127f*opposite),running);
            pitch+=2*lag-1.8f*beat;
            height-=.022f*speed;
            pitch+=running*(4+2*lag);
            hand+=V(.042f*lag,.035f*lag,-.022f*stride);
        }
        string tint="+d6eeff";
        Quaternion sword=Quaternion.Euler(bladePitch,bladeYaw,0);
        bool unarmed=boss&&!common;
        if(f.attacking&&!unarmed){
            SwordStrike(f,ref yaw,ref pitch,ref height,ref transfer,ref stride,ref hand,ref sword);
            if(!boss&&f.age<Stats(f).wind+Stats(f).active)tint="+80ffff";
        }
        if(IsSpell(f.move)){
            bool ice=f.move==Move.Ice;
            float u=f.age/Windup(f.move), t=f.age-Windup(f.move);
            float draw=Ease(u/.54f);
            float push=Ease((u-.51f)/.51f);
            float hold=draw*(1-Ease((t-(ice?.03f:.21f))/.18f));
            float kick=Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/.18f));
            yaw=Mathf.Lerp(yaw,Mathf.Lerp(-34,34,push),hold);
            pitch+=hold*(Mathf.Lerp(ice?5:-13,14,push)-kick*12);
            height-=hold*(ice?.09f:.055f+.06f*push);
            transfer=hold*(-.08f+.21f*push-.09f*kick);
            hand=Vector3.Lerp(hand,V(.39f,.97f+.16f*draw,.12f-.22f*push),hold);
            bladePitch-=hold*16; bladeYaw+=hold*47;
        }
        float coverBlend=0;
        if(f.move==Move.Punish){
            float lift=Ease(f.age/.39f);
            float slam=Ease((f.age-.593f)/.16f);
            float release=Ease((f.age-1.07f)/.54f);
            float weight=lift*(1-release);
            float brace=Ease((f.age-.34f)/.19f)*(1-slam);
            yaw=Mathf.Lerp(yaw,Mathf.Lerp(24,-11,slam),weight);
            pitch=Mathf.Lerp(0,Mathf.Lerp(-15,36,slam),weight);
            height+=weight*(-.07f+.18f*brace-.21f*slam);
            hand=Vector3.Lerp(hand,V(.1f,Mathf.Lerp(1.69f,.91f,slam),.48f),weight);
            bladePitch=Mathf.Lerp(bladePitch,Mathf.Lerp(-114,-15,slam),weight);
            bladeYaw=Mathf.Lerp(bladeYaw,-yaw,weight);
            stride=Mathf.Sin(f.age*15)*.71f*(1-Ease(f.age/.42f));
        }else if(f.move==Move.Execute){
            float load=Ease(f.age/.215f);
            float drive=Ease((f.age-.254f)/.17f);
            float pull=Ease((f.age-.59f)/.26f);
            float settle=Ease((f.age-.81f)/.42f);
            float weight=load*(1-settle);
            yaw=Mathf.Lerp(yaw,Mathf.Lerp(52,-14,drive)+38*pull,weight);
            pitch=Mathf.Lerp(pitch,-11+39*drive-33*pull,weight);
            height-=weight*(.09f+.11f*drive-.16f*pull);
            bladePitch=Mathf.Lerp(bladePitch,-pitch-14+27*pull,weight);
            bladeYaw=Mathf.Lerp(bladeYaw,-yaw+8+49*pull,weight);
            hand=Vector3.Lerp(hand,V(.13f,1.21f-.19f*pull,-.47f+1.13f*drive-.67f*pull),weight);
            stride=.73f*Mathf.Sin(f.age*11)*weight;
            if(f.age<.67f) tint="+fff0aa";
        }else if(f.move==Move.Block||(boss&&Covered())){
            float blend=1;
            if(f.attacking){
                var a=Stats(f);
                blend=f.age<a.wind?Ease((a.wind-.245f-f.age)/.105f):Ease((f.age-a.wind-a.active-.29f)/.1f);
            }
            coverBlend=blend;
            float parryMoment=f.attacking?counterTime:enemyParry?parryBeat:-1;
            float sweep=boss?Ease(1-Mathf.Abs(f.age-parryMoment)/.15f):Ease(parryTime/ParryWindow);
            yaw=Mathf.Lerp(yaw,-19+32*sweep,blend);
            pitch=Mathf.Lerp(pitch,8,blend);
            hand=Vector3.Lerp(hand,V(.28f,1,.5f),blend);
            bladeYaw=Mathf.Lerp(bladeYaw,-49-42*sweep,blend);
            bladePitch=Mathf.Lerp(bladePitch,-37,blend);
            height-=.09f*blend;
        }else if(f.move==Move.Sidestep){
            float hop=Mathf.Sin(Mathf.PI*Mathf.Clamp01(f.age/.43f));
            lateral=hop*Mathf.Sign(Vector3.Dot(sidestep,f.root.right))*2;
            height+=.18f*hop;
            pitch=17*hop;
            bladeYaw=45*hop; stride=hop;
        }else if(f.move==Move.Stun){
            float stagger=Ease(f.age/.09f)*Ease(((boss?1.85f:.84f)-f.age)/.23f);
            pitch+=(boss&&hero.move==Move.Execute?14:29)*stagger; height-=.22f*stagger;
            bladePitch=15; bladeYaw=68;
        }else if(!boss&&leftDown&&f.move==Move.Idle){
            float wind=Ease(heldTime/HeavyHold);
            yaw+=9*wind; bladeYaw+=44*wind; bladePitch-=28*wind;
            hand+=V(.04f,.26f,.106f)*wind;
        }
        float sprint=boss?(f.move==Move.Idle?Ease((travel*4.6f-2.12f)/1.62f):0)
                         :Ease((travel-.39f)/.56f)*(trail?1-air:Running(f));
        if(!trail&&sprint>0){
            pitch+=13*sprint;
            bladePitch-=15*sprint;
            transfer+=.094f*sprint;
            height-=.049f*sprint;
        }
        if(trail){
            yaw=12*stride+9*lookTurn+breath*55;
            pitch=3+9*speed+16*crouch+8*air+beat*1.4f;
            lateral=lean*1.4f;
            height=breath*(1-speed)-speed*(.043f+.034f*beat)-.187f*crouch-.036f*air;
            float push=Mathf.Cos(f.step*2-.55f);
            pitch+=sprint*(16+3*push)+9*launchLean;
            yaw+=sprint*(-3*stride+2*Mathf.Cos(f.step));
            height+=sprint*(-.059f+.029f*push+.034f*beat);
            transfer=.048f*crouch+.106f*sprint+.065f*launchLean;
        }
        if(boss&&f.move==Move.Idle){
            // Shift over the planted leg and rise at mid-stance.
            float phase=Mathf.Cos(f.step)*speed;
            height+=.033f*beat+.019f*speed-.018f*speed*Mathf.Cos(2*f.step+2.65f);
            stride=.36f*stride-.64f*phase;
        }
        if(natural&&!boss&&f.move==Move.Idle){
            float settle=Mathf.Cos(2*f.step-.68f)*speed;
            pitch+=1.8f*settle;
            height+=.014f*settle;
            yaw+=3.6f*speed*Mathf.Sin(f.step-.42f);
        }
        if(unarmed)BrawlPose(f,stride,speed,ref pitch,ref yaw,ref height,ref transfer);
        f.arm.localPosition=hand;
        f.arm.localRotation=f.attacking?Quaternion.Slerp(sword,Quaternion.Euler(-37,-54,-55),coverBlend):Quaternion.Euler(bladePitch,bladeYaw,0);
        f.blade.sharedMaterial=Paint(tint=="+d6eeff"?Edge:tint);
        float tuck=f.move==Move.Roll?Ease(f.age/.112f)*(1-Ease((f.age-.316f)/.157f)):0;
        if(f.hp==0&&lethalFinish) FallPose(f);
        else if(f.hp==0){
            f.body.localRotation=Quaternion.Euler(-88,0,0);
            f.body.localPosition=Vector3.up*.14f;
        }else if(f.move==Move.Roll){
            ShoulderRoll(f,tuck,pitch,yaw,stride,lateral,height,transfer);
        }else{
            f.body.localRotation=Quaternion.Euler(pitch-16*f.recoil,yaw,(1-.68f*sprint)*(3*stride+(boss?2.6f:4)*Mathf.Cos(f.step)*speed)+6*f.recoil-7*lateral);
            // Turn around the pelvis, leaving the planted foot independent of the rib cage.
            var hips=Vector3.up*.84f;
            f.body.localPosition=hips-f.body.localRotation*hips+V(.044f*stride+.07f*lateral,height,transfer-.12f*f.recoil);
        }
        if(f.age<f.blendTime&&f.hp>0){
            float alpha=Ease(f.age/f.blendTime);
            f.body.localRotation=Quaternion.Slerp(f.fromTorso,f.body.localRotation,alpha);
            f.body.localPosition=Vector3.Lerp(f.fromHip,f.body.localPosition,alpha);
            Vector3 offset=Vector3.forward*.2665f;
            Vector3 center=Vector3.Lerp(f.fromHand+f.fromSword*offset,f.arm.localPosition+f.arm.localRotation*offset,alpha);
            f.arm.localRotation=Quaternion.Slerp(f.fromSword,f.arm.localRotation,alpha);
            f.arm.localPosition=center-f.arm.localRotation*offset;
        }
        Spine(f,stride,speed,lateral,tuck);
        if(!boss)FlexWaist(f,tuck);
        if(!unarmed)FitGrip(f);
        if(boss) f.cape.localRotation=Quaternion.Euler(12-8*tuck+16*speed+stride*4+breath*75,0,2*stride);
        Vector3 local=f.body.InverseTransformDirection(gait.normalized);
        float plant=f.attacking?Ease(f.age/.14f)*(1-Ease((f.age-Stats(f).wind-Stats(f).active)/Stats(f).recovery)):0;
        if(IsSpell(f.move)) plant=Ease(f.age/.16f)*(1-Ease((f.age-Windup(f.move))/(f.move==Move.Ice?.25f:.39f)));
        if(f.move==Move.Execute) plant=Ease(f.age/.27f)*(1-Ease((f.age-.68f)/.55f));
        if(f.move==Move.Punish) plant=Ease(f.age/.4f)*(1-Ease((f.age-1.02f)/.59f));
        for(int i=0;i<2;i++){
            float sign=i*2-1;
            f.feet[i].localPosition=V(sign*.133f,.25f+Mathf.Max(0,sign*Mathf.Cos(f.step))*speed*.135f,0)+local*(stride*sign*.19f);
            f.feet[i].localPosition+=V(.045f*sign,0,-.17f*sign)*plant;
            f.feet[i].localPosition+=V(.035f*sign,.35f,.38f+sign*.07f)*tuck;
            f.feet[i].localRotation=Quaternion.Euler(-63*tuck-sign*stride*25*local.z,0,sign*stride*19*local.x);
            if(f.hp>0){
                float swing=Mathf.Max(0,sign*Mathf.Cos(f.step));
                float lift=swing*swing*speed;
                Vector3 along=f.root.InverseTransformDirection(gait.normalized);
                float step=sign*Mathf.Asin(Mathf.Clamp(Mathf.Sin(f.step),-1,1))*.248f*speed;
                if(boss)step/=f.root.localScale.x;
                Vector3 anchor=V(sign*(.149f+.06f*plant-(boss?.023f:.044f)*speed),.249f+.215f*lift,-sign*(.065f*(1-speed)+.18f*plant))+along*step;
                if(trail){
                    float walk=1-Ease((speed-.44f)/.5f);
                    anchor.z=Mathf.Lerp(anchor.z,sign*(Mathf.Sin(f.step)*.269f-.02f),walk*Ease(speed/.32f));
                    anchor.y-=walk*lift*.066f;
                    anchor=Vector3.Lerp(anchor,V(sign*.131f,sign>0?.56f:.38f,sign>0?.28f:-.34f),air);
                }
                float support=f.move==Move.Roll?1-Ease(f.age/.09f)+Ease((f.age-.36f)/.13f):1;
                var foot=f.feet[i];
                Quaternion angle=Quaternion.Euler(lift*32*along.z,sign*10+12*lateral,-lift*25*along.x);
                if(unarmed&&f.move==Move.Punish)PunishFoot(f,sign,ref anchor,ref angle);
                else if(boss&&f.move==Move.Rush)RushFoot(f,sign,ref anchor,ref angle);
                else if(boss&&speed>0)ArmorStep(f,sign,along,speed,sprint,ref anchor,ref angle);
                else if(sprint>0)SprintFoot(f,sign,sprint,ref anchor,ref angle);
                foot.localPosition=Vector3.Lerp(foot.localPosition,f.body.InverseTransformPoint(f.root.TransformPoint(anchor)),support);
                if(trail)angle=Quaternion.Slerp(angle,Quaternion.Euler(sign>0?13:55,sign*8,0),air);
                foot.localRotation=Quaternion.Slerp(foot.localRotation,Quaternion.Inverse(f.body.localRotation)*angle,support);
            }
            if(!boss&&tuck>0){
                var foot=f.feet[i];
                foot.localPosition=Vector3.Lerp(foot.localPosition,V(sign*.142f,.78f+.053f*sign,.198f+sign*.06f),tuck);
                foot.localRotation=Quaternion.Slerp(foot.localRotation,Quaternion.Euler(61,sign*8,0),tuck);
            }
            if(unarmed)BrawlArm(f,i,sign);
            else Articulate(f,i,sign,stride,tuck);
        }
        if(!boss&&f.move==Move.Roll&&f.hp>0)RollSupport(f);
    }
}
