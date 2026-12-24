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
        bool heavy=attacker.move==Move.Heavy;
        force=finish?1.55f:heavy?1.25f:.85f;
        freeze=finish?.094f:heavy?.077f:.042f;
        shake=finish?.155f:heavy?.13f:.074f;
        victim.recoil=1;
        victim.knock=direction*(finish?9:heavy?6:3.6f);
        sparkAge=0;
        contact=victim.pos+Vector3.up*(victim==guard?1.3f:.95f)-direction*.37f;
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
        float stride=Mathf.Sin(f.step)*speed;
        float lateral=Vector3.Dot(gait,f.root.right)/4.6f;
        float breath=Mathf.Sin(Time.time*3.7f)*.023f;
        float yaw=(boss?-25:25), pitch=7*Vector3.Dot(gait,f.root.forward)/4.6f, height=breath+.065f*Mathf.Abs(stride);
        float bladeYaw=(boss?5:-10)+stride*5, bladePitch=-9+stride*8;
        Vector3 hand=V(.23f,.87f+.04f*stride,.08f-.055f*stride);
        string tint="+d6eeff";
        if(f.attacking){
            var a=Stats(f);
            float t=f.age-a.wind;
            float load=Ease(f.age/(a.wind*.78f));
            if(!boss&&f.move==Move.Heavy) load=.66f+.34f*load;
            float recover=Ease((t-a.active)/a.recovery);
            float weight=load*(1-recover);
            bool thrust=f.move==Move.Thrust;
            bool heavy=f.move==Move.Heavy;
            float swing=thrust?Ease((t+.045f)/.14f):Ease((t+.09f)/.19f);
            float twist=thrust?Mathf.Lerp(38,-6,swing):Mathf.Lerp(39,-41,swing);
            yaw=Mathf.Lerp(yaw,twist,weight);
            pitch=Mathf.Lerp(0,Mathf.Lerp(thrust?15:-9,thrust?23:14,swing),weight);
            height-=weight*(thrust?.17f:.07f);
            if(thrust){
                // Draw the point back at the hip, then extend on a straight line.
                hand=Vector3.Lerp(hand,V(.21f,1.08f,Mathf.Lerp(-.58f,.58f,swing)),weight);
                bladeYaw=Mathf.Lerp(bladeYaw,-twist-4,weight);
                bladePitch=Mathf.Lerp(bladePitch,-pitch,weight);
            }else{
                hand+=V(.06f,heavy?.39f:.12f,.16f)*weight;
                bladeYaw=Mathf.Lerp(bladeYaw,Mathf.Lerp(57,-62,swing),weight);
                bladePitch=Mathf.Lerp(bladePitch,Mathf.Lerp(heavy?-51:-12,9,swing),weight);
            }
            if(f.move==Move.Rush){
                float run=Ease((f.age-.17f)/.18f)*(1-Ease((f.age-.67f)/.16f));
                stride=run*Mathf.Sin(f.age*24);
                height-=.21f*run;
                pitch+=24*run;
                bladeYaw+=48*run;
                bladePitch+=13*run;
                hand.y-=.36f*run;
            }
            if(f.move==Move.Flurry){
                float side=pulse%2==0?1:-1;
                float arc=Mathf.Lerp(1,-1,Ease((t+.075f)/.15f));
                yaw=Mathf.Lerp(-25,side*arc*35,weight);
                bladeYaw=Mathf.Lerp(5,side*arc*60,weight);
                bladePitch=Mathf.Lerp(-9,pulse==3?Mathf.Lerp(-68,16,swing):arc*16,weight);
                hand.x=side*.24f;
                hand.y+=weight*(pulse==3?.46f:.2f);
            }
            if(!boss&&f.move==Move.Light){
                if(combo==2){
                    // Reverse across the torso from a low guard.
                    yaw=Mathf.Lerp(25,Mathf.Lerp(-42,47,swing),weight);
                    bladeYaw=Mathf.Lerp(-10,Mathf.Lerp(-60,55,swing),weight);
                    bladePitch=Mathf.Lerp(-9,Mathf.Lerp(21,-34,swing),weight);
                    hand+=V(-.23f,.41f*swing-.12f,0)*weight;
                }else if(combo==3){
                    float chop=Ease((t+.115f)/.161f);
                    yaw=Mathf.Lerp(25,Mathf.Lerp(12,-10,chop),weight);
                    pitch=Mathf.Lerp(0,Mathf.Lerp(-14,22,chop),weight);
                    bladeYaw=Mathf.Lerp(-10,-yaw,weight);
                    bladePitch=Mathf.Lerp(-9,Mathf.Lerp(-90,4,chop),weight);
                    hand=Vector3.Lerp(hand,V(.09f,Mathf.Lerp(1.72f,1.02f,chop),.44f),weight);
                    height-=.12f*chop*weight;
                }
            }
            if(!boss&&t<a.active) tint="+80ffff";
        }
        if(IsSpell(f.move)){
            float charge=Ease(f.age/Windup(f.move));
            float release=Ease((f.age-Windup(f.move))/.28f);
            yaw=Mathf.Lerp(25,-36,charge*(1-release));
            pitch=12*charge*(1-release);
            hand=V(.39f,1.13f,.4f);
            bladePitch=-20; bladeYaw=41;
        }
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
            float beat=f.attacking?counterTime:enemyParry?parryBeat:-1;
            float sweep=boss?Ease(1-Mathf.Abs(f.age-beat)/.15f):Ease(parryTime/ParryWindow);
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
        f.arm.localPosition=hand;
        f.arm.localRotation=Quaternion.Euler(bladePitch,bladeYaw,0);
        f.blade.sharedMaterial=Paint(tint=="+d6eeff"?Edge:tint);
        float tuck=f.move==Move.Roll?Ease(f.age/.095f)*(1-Ease((f.age-.31f)/.17f)):0;
        if(f.hp==0&&lethalFinish) FallPose(f);
        else if(f.hp==0){
            f.body.localRotation=Quaternion.Euler(-88,0,0);
            f.body.localPosition=Vector3.up*.14f;
        }else if(f.move==Move.Roll){
            float phase=Ease((f.age-.018f)/.396f);
            float land=Ease((f.age-.33f)/.06f)*(1-Ease((f.age-.39f)/.1f));
            float lean=18*tuck+14*land;
            Vector3 localRoll=f.root.InverseTransformDirection(f.rollDir);
            Vector3 axis=Quaternion.Euler(0,-13,0)*Vector3.Cross(Vector3.up,localRoll).normalized;
            f.body.localRotation=Quaternion.AngleAxis(360*phase,axis)*Quaternion.Euler(lean,Mathf.Lerp(25,-20,tuck),19*tuck);
            Vector3 pivot=V(.15f*tuck,.90f+.12f*tuck,.09f*tuck);
            f.body.localPosition=Vector3.up*(.9f-.14f*tuck+.16f*Mathf.Sin(phase*Mathf.PI)-.08f*land)-f.body.localRotation*pivot;
            float rise=Ease((f.age-.375f)/.115f);
            f.body.localRotation=Quaternion.Slerp(f.body.localRotation,Quaternion.Euler(pitch,yaw,3*stride-7*lateral),rise);
            f.body.localPosition=Vector3.Lerp(f.body.localPosition,Vector3.up*height,rise);
            f.arm.localPosition+=V(.17f,.12f,.22f)*tuck;
            f.arm.localRotation=Quaternion.Slerp(f.arm.localRotation,Quaternion.Euler(-15,89,0),tuck);
        }else{
            f.body.localRotation=Quaternion.Euler(pitch-16*f.recoil,yaw,3*stride+6*f.recoil-7*lateral);
            f.body.localPosition=V(0,height,-.12f*f.recoil);
        }
        if(f.age<f.blendTime&&f.hp>0){
            float alpha=Ease(f.age/f.blendTime);
            f.body.localRotation=Quaternion.Slerp(f.fromTorso,f.body.localRotation,alpha);
            f.body.localPosition=Vector3.Lerp(f.fromHip,f.body.localPosition,alpha);
            f.arm.localRotation=Quaternion.Slerp(f.fromSword,f.arm.localRotation,alpha);
            f.arm.localPosition=Vector3.Lerp(f.fromHand,f.arm.localPosition,alpha);
        }
        f.cape.localRotation=Quaternion.Euler(12-8*tuck+16*speed+stride*4+breath*75,0,2*stride);
        Vector3 local=f.body.InverseTransformDirection(gait.normalized);
        float plant=f.attacking?Ease(f.age/.14f)*(1-Ease((f.age-Stats(f).wind-Stats(f).active)/Stats(f).recovery)):0;
        if(f.move==Move.Execute) plant=Ease(f.age/.27f)*(1-Ease((f.age-.68f)/.55f));
        if(f.move==Move.Punish) plant=Ease(f.age/.4f)*(1-Ease((f.age-1.02f)/.59f));
        for(int i=0;i<2;i++){
            float sign=i*2-1;
            f.feet[i].localPosition=V(sign*.133f,.25f+Mathf.Max(0,sign*Mathf.Cos(f.step))*speed*.135f,0)+local*(stride*sign*.19f);
            f.feet[i].localPosition+=V(.045f*sign,0,-.17f*sign)*plant;
            f.feet[i].localPosition+=V(.035f*sign,.35f,.38f+sign*.07f)*tuck;
            f.feet[i].localRotation=Quaternion.Euler(-63*tuck-sign*stride*25*local.z,0,sign*stride*19*local.x);
            Articulate(f,i,sign,stride,tuck);
        }
    }
}






























