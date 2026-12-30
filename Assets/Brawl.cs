using UnityEngine;

public partial class Sanctuary {
    // Keep the AI's attack slots, with a separate unarmed timeline and reach.
    Strike BrawlTiming(Move move){
        if(move==Move.Thrust)return new Strike(.53f,.145f,.53f,2.18f,1.72f,.85f,20);
        if(move==Move.Rush)return new Strike(.73f,.18f,.73f,2.16f,.38f,.45f,32);
        if(move==Move.Flurry)return new Strike(pulse==0?.47f:pulse==3?.356f:.273f,.104f,pulse==3?.74f:.092f,2.09f,.395f,.38f,pulse==3?19:11);
        return new Strike(.82f,.16f,.81f,2.48f,.35f,.11f,28);
    }
    readonly Vector3[] fistAim=new Vector3[2];
    readonly float[] fistReach=new float[2];
    float raisedFists;
    bool trollLeft;
    float SwingSide=>guard.move==Move.Flurry?(pulse%2==0?1:-1):trollLeft?-1:1;

    void BrawlPose(Fighter f,float stride,float speed,ref float pitch,ref float yaw,ref float height,ref float transfer){
        bool punish=f.move==Move.Punish;
        bool slam=f.move==Move.Heavy||punish;
        bool volley=f.move==Move.Flurry;
        bool rush=f.move==Move.Rush;
        bool finisher=volley&&pulse==3;
        bool punching=f.attacking||punish;
        var a=Stats(f);
        float wind=punish?PunishContact:a.wind;
        float age=f.age, t=age-wind;
        float side=SwingSide;
        float lead=slam?.321f:rush?.254f:volley?(pulse==3?.207f:.163f):.223f;
        float draw=Ease(age/Mathf.Max(.075f,wind-lead));
        float progress=Mathf.Clamp01(1+t/lead);
        float hit=progress*progress*(2-progress);
        float follow=Ease(t/(slam?.17f:.124f));
        float release=Ease((t-(slam?.215f:.075f))/(punish?.625f:a.recovery*.84f));
        if(volley&&pulse<3)release=0;
        float effort=punching?draw*(1-release):0;
        float turn=finisher?57:volley?42:rush?38:31;
        float brace=f.move==Move.Block?Ease(age/.136f):0;
        if(f.attacking&&coverWindup&&(!volley||pulse==0))
            brace=Ease(age/.133f)*(1-Ease((t+lead+.209f)/.209f));
        raisedFists=effort*(1-hit)*(slam?1:rush?.63f:.15f);
        if(punching){
            float load=rush?Ease(age/.27f)*(1-Ease((age-.27f)/.15f)):0;
            float flight=rush?Ease((age-.27f)/.17f)*(1-Ease((age-.58f)/.15f)):0;
            yaw=Mathf.Lerp(-7,slam?4-9*hit:side*Mathf.Lerp(turn,-turn-12*follow,hit),effort);
            pitch=Mathf.Lerp(13,slam?Mathf.Lerp(-21,64,hit):Mathf.Lerp(7,rush?39:25,hit),effort)+16*load+15*flight;
            if(finisher)pitch+=effort*Mathf.Lerp(-18,16,hit);
            height=Mathf.Lerp(-.048f,slam?.056f-.39f*hit:-.061f-(rush?.135f:.054f)*hit,effort)-.168f*load+.112f*flight;
            transfer=Mathf.Lerp(0,Mathf.Lerp(-.08f,slam?.22f:.195f,hit),effort)+.137f*flight;
            if(punish){
                float launch=Ease((age-.06f)/.15f);
                float land=Ease((age-.30f)/.152f);
                float amount=Ease(f.stepTravel/1.2f);
                float dip=Ease(age/.104f)*(1-launch)+land*(1-Ease((age-.451f)/.14f));
                pitch+=amount*(27*(launch-land)+13*dip);
                height+=amount*(.068f*(launch-land)-.118f*dip);
                transfer+=amount*(.115f*launch-.115f*land-.06f*dip);
            }
        }else if(f.move==Move.Idle){
            pitch+=14;
            yaw=11*stride+5*Mathf.Sin(age*2.7f);
            height-=.051f;
        }
        float distance=Vector3.Distance(hero.pos,f.pos)/f.root.localScale.x;
        for(int i=0;i<2;i++){
            float s=i*2-1;
            Vector3 low=V(s*(.432f+.033f*speed),.653f+.085f*s*stride,.407f-.312f*s*stride+.042f*Mathf.Sin(age*4+s));
            if(f.move==Move.Stun||f.hp<=0)low=V(s*.39f,.38f,.54f);
            Vector3 goal=low;
            if(slam){
                Vector3 top=V(s*.327f,2.006f,.205f);
                var down=V(s*.174f,punish?.498f:.114f,Mathf.Clamp(distance-.277f,.61f,1.04f));
                goal=Vector3.Lerp(top,down,hit);
                goal.z+=.445f*Mathf.Sin(hit*Mathf.PI);
                if(punish){
                    float gather=Ease((age-.105f)/.304f);
                    goal=Vector3.Lerp(V(s*.546f,1.057f,-.121f),goal,gather);
                }
            }else if(s==side){
                bool upper=volley&&pulse==2;
                var start=V(s*(volley?.742f:.635f),upper?.573f:finisher?1.81f:rush?1.686f:1.202f,rush?.044f:-.239f);
                var finish=V(s*(.065f-(volley?.535f:.213f)*follow),rush?.678f:upper?1.035f:.862f,Mathf.Clamp(distance-.277f,.59f,1.39f));
                goal=Vector3.Lerp(start,finish,hit);
                float arc=Mathf.Sin(hit*Mathf.PI);
                goal.x+=s*(volley?.337f:.103f)*arc;
                goal.y+=finisher?.32f*arc:rush?.28f*arc:upper?-.235f*arc:.038f*arc;
                if(finisher)goal.y-=.28f*follow;
                goal.z-=.164f*follow;
            }else{
                goal=Vector3.Lerp(V(s*.36f,1.103f,.608f),V(s*.54f,.68f,-.06f),hit);
            }
            var target=Vector3.Lerp(low,goal,effort);
            if(volley&&pulse>0&&age<wind)target=goal;
            if(brace>0)target=Vector3.Lerp(target,V(s*.176f,1.405f+.09f*s,.557f),brace);
            // Blend the actual last pose on every transition, including interrupted blocks.
            float blend=volley&&pulse>0?wind-lead:f.move==Move.Hurt?.106f:.164f;
            if(f.blendTime>0&&age<blend){
                var prior=f.priorFists[i];
                target=Vector3.Lerp(prior,target,Ease(age/blend));
            }
            fistAim[i]=target;
            fistReach[i]=slam||side==s?effort*hit:0;
        }
    }
    void BrawlArm(Fighter f,int i,float s){
        var shoulder=guardShoulders[i];
        var target=f.body.InverseTransformPoint(f.root.TransformPoint(fistAim[i]));
        // Route the hand around the outside of the shoulder instead of flipping the
        // direction of a fully folded two-bone arm as the fist is pulled back.
        float nearShoulder=1-Ease((Mathf.Abs(target.y-shoulder.y)-.13f)/.31f);
        float behind=1-Ease((target.z-shoulder.z+.09f)/.44f);
        float outer=Mathf.Max(s*target.x,s*shoulder.x+.255f);
        target.x=Mathf.Lerp(target.x,s*outer,nearShoulder*behind);
        var ray=Vector3.ClampMagnitude(target-shoulder,.853f);
        // Correct clearance after routing the elbow. The player-facing half-space
        // is convex, so clipping the reach cannot put the hand through the torso.
        if(f.attacking||f.move==Move.Punish){
            var other=f.body.InverseTransformPoint(hero.pos);
            var up=f.body.InverseTransformDirection(Vector3.up);
            var normal=Vector3.ProjectOnPlane(shoulder-other,up).normalized;
            float gap=Vector3.Dot(shoulder+ray-other,normal);
            float limit=.378f/f.root.localScale.x;
            if(gap<limit)ray+=normal*(limit-gap);
        }
        var axis=ray.normalized;
        var pole=V(s*1.21f,-.87f,-.66f);
        var bend=Vector3.ProjectOnPlane(pole,axis).normalized;
        float reach=Mathf.Min(ray.magnitude,.853f);
        Vector3 knuckle=shoulder+axis*reach;
        Vector3 elbow=shoulder+axis*(reach*.5f)+bend*Mathf.Sqrt(.43f*.43f-.25f*reach*reach);
        var hand=f.gloves[i];
        hand.localPosition=knuckle;
        var wrist=Quaternion.LookRotation((knuckle-elbow).normalized,-bend)*Quaternion.Euler(0,0,-s*(18+59*fistReach[i]));
        hand.localRotation=f.blendTime>0?Quaternion.Slerp(Quaternion.Inverse(f.body.localRotation)*f.priorWrists[i],wrist,Ease(f.age/.14f)):wrist;
        Join(f.upper[i],shoulder,elbow);Join(f.lower[i],elbow,knuckle);
        Leg(f,i,s);
    }
    bool CheckContinuity(){
        common=false;
        float drift=0,peakLift=0,maxJump=0,maxTransition=0;
        var prev=new Vector3[2];
        foreach(float gap in new[]{1.65f,2.96f,3.87f}){
            ResetFight();guard.pos=right*(gap*.5f);hero.pos=-guard.pos;
            Pose(guard);
            Pressure(hero,100,false);
            Vector3 plant=Vector3.zero;
            for(int j=1;j<=108;j++){
                Tick(guard,hero,.01f);Pose(guard);
                var foot=guard.feet[0];
                Vector3 heel=foot.TransformPoint(V(0,-.245f,-.114f));
                if(j==37)plant=heel;
                if(j>37&&j<100)drift=Mathf.Max(drift,Vector3.Distance(plant,heel));
                peakLift=Mathf.Max(peakLift,heel.y);
            }
        }
        foreach(var move in new[]{Move.Heavy,Move.Thrust,Move.Flurry,Move.Rush}){
            ResetFight();guard.pos=right;hero.pos=-right;
            guard.StartMove(Move.Block);guard.age=.36f;
            Pose(guard);
            BeginStrike(move);coverWindup=true;
            for(int i=0;i<2;i++)prev[i]=guard.gloves[i].position;
            for(int j=0;j<720;j++){
                AdvanceDuel(Vector3.zero,right,1f/240);
                Pose(guard);
                for(int i=0;i<2;i++){
                    var p=guard.gloves[i].position;
                    float jump=Vector3.Distance(p,prev[i]);
                    if(jump>.124f&&jump>maxJump)Debug.Log($"FIST peak={jump:F4} move={guard.move} age={guard.age:F3} index={i} pulse={pulse}");
                    maxJump=Mathf.Max(maxJump,jump);
                    if(guard.age<.015f)maxTransition=Mathf.Max(maxTransition,jump);
                    prev[i]=p;
                }
                if(guard.move==Move.Idle&&guard.age>.18f)break;
            }
        }
        Debug.Log($"CONTINUITY heel={drift:F5} lift={peakLift:F3} transition={maxTransition:F4} peak240={maxJump:F4}");
        ResetFight();
        return drift<.002f&&peakLift>.2f&&maxTransition<.06f&&maxJump<.19f;
    }
    bool CheckBrawl(){
        common=false;ResetFight();
        bool ok=!guard.arm.gameObject.activeSelf;
        float floor=10,peak=0;
        foreach(var move in new[]{Move.Heavy,Move.Thrust,Move.Flurry,Move.Rush}){
            ResetFight();
            BeginStrike(move);
            guard.pos=right*.92f;hero.pos=-right*.92f;
            guard.age=Stats(guard).wind;
            bool touch=FistContact();
            ok&=touch;
            if(move==Move.Heavy)floor=guard.gloves[0].position.y;
            for(int j=0;j<18;j++){
                guard.age=j/18f*Stats(guard).wind;
                Pose(guard);
                peak=Mathf.Max(peak,guard.gloves[0].position.y);
            }
            Debug.Log($"BRAWL {move} contact={touch}");
        }
        common=true;ResetFight();ok&=guard.arm.gameObject.activeSelf;
        common=false;ResetFight();
        Debug.Log($"BRAWL ground={floor:F2} peak={peak:F2} contact={ok}");
        return CheckContinuity()&&ok&&floor<.33f&&peak>2.1f;
    }
    bool FistContact(){
        Pose(guard);
        if(guard.move==Move.Heavy){
            Vector3 center=(guard.gloves[0].position+guard.gloves[1].position)*.5f;
            Vector3 delta=hero.pos-center;
            delta.y=0;
            return delta.sqrMagnitude<1.27f*1.27f;
        }
        var fist=guard.gloves[SwingSide<0?0:1].position;
        var separation=hero.pos-fist;
        separation.y=0;
#if UNITY_EDITOR
        if(encounter!=null&&guard.move==Move.Rush&&trace!=null){
            trace.minFist=Mathf.Min(trace.minFist,separation.magnitude);
            if(Safe&&separation.sqrMagnitude<.52f*.52f)trace.safe=1;
        }
#endif
        return separation.sqrMagnitude<.52f*.52f;
    }
}
