#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class Sanctuary {
    // Compare the live sector with a family of hypothetical stationary vertical capsules.
    // All samples share the same unrestricted swing. No damage is applied to the real guard.
    struct ProbeFrame {
        public Vector3 root,forward,basePoint,tip;
        public float age;
        public bool active;
    }
    static float Separation(ProbeFrame frame,Vector3 target){
        // Convex squared distance from blade axis to the upright segment.
        var start=frame.basePoint-target;
        var delta=frame.tip-frame.basePoint;
        float D(float t){
            var v=start+t*delta;
            v.y-=Clamp(v.y,.32f,1.57f);
            return v.sqrMagnitude;
        }
        float lo=0,hi=1;
        for(int i=0;i<18;i++){
            float a=(lo*2+hi)/3,b=(lo+hi*2)/3;
            if(D(a)<D(b))hi=b;else lo=a;
        }
        return Sqrt(Min(Min(D(0),D(1)),D((lo+hi)/2)));
    }
    static void MeasureCrossings(List<ProbeFrame> frames,int variant,Strike strike,List<string> results){
        Vector3 Target(float z,float x,float speed,float age)=>new Vector3(x+speed*(age-strike.wind),0,z);
        foreach(float z in new[]{1.55f,1.85f,2.15f,2.45f,2.75f})
        foreach(float x in new[]{-.8f,-.4f,0f,.4f,.8f})
        foreach(float speed in new[]{-5f,-2.5f,0f,2.5f,5f}){
            var origin=Target(z,x,speed,0);
            float degrees=Atan2(origin.x,z)*Rad2Deg;
            bool allowed=variant switch{
                1=>degrees<=0 && origin.magnitude<=2.5f,
                2=>degrees>=0 && degrees<=60 && origin.magnitude<=2.5f,
                3=>Abs(degrees)<=10 && origin.magnitude<=2.6f,
                _=>degrees>=-60 && degrees<=0 && origin.magnitude<=2.7f
            };
            float reference=-1;
            foreach(var frame in frames){
                if(frame.age<strike.wind||frame.age>=strike.wind+strike.active)continue;
                if(Separation(frame,Target(z,x,speed,frame.age))<=.39f){reference=frame.age;break;}
            }
            foreach(int stride in new[]{8,4,2}){
                float logic=-1,point=-1,sweep=-1,early=-1,angular=-1,linearGap=99,angularGap=99,trueGap=99;
                for(int i=stride-1;i<frames.Count;i+=stride){
                    var f=frames[i];
                    float dt=stride/240f;
                    if(f.age<strike.wind-.05f||f.age-dt>=strike.wind+strike.active)continue;
                    var d=Target(z,x,speed,f.age)-f.root;
                    if(f.age>=strike.wind && logic<0 && d.magnitude<=strike.reach&&Vector3.Dot(f.forward,d.normalized)>=strike.cos)logic=f.age;
                    if(f.age>=strike.wind && f.age<strike.wind+strike.active && point<0 && Separation(f,d+f.root)<=.39f)point=f.age;
                    if(i<stride)continue;
                    var prev=frames[i-stride];
                    for(int j=1;j<=stride;j++){
                        float t=(float)j/stride;
                        float age=frames[i-stride+j].age;
                        if(age<strike.wind-.05f || age>=strike.wind+strike.active)continue;
                        var pose=new ProbeFrame{basePoint=Vector3.Lerp(prev.basePoint,f.basePoint,t),tip=Vector3.Lerp(prev.tip,f.tip,t)};
                        var target=Target(z,x,speed,age);
                        float distance=Separation(pose,target);
                        if(age>=strike.wind){
                            pose.tip=pose.basePoint+Vector3.Slerp(prev.tip-prev.basePoint,f.tip-f.basePoint,t);
                            float arcGap=Separation(pose,target);
                            linearGap=Min(linearGap,distance);
                            angularGap=Min(angularGap,arcGap);
                            trueGap=Min(trueGap,Separation(frames[i-stride+j],target));
                            if(arcGap<=.39f && angular<0)angular=f.age;
                        }
                        if(distance>.39f)continue;
                        if(early<0)early=f.age;
                        if(age>=strike.wind && sweep<0)sweep=f.age;
                    }
                }
                results.Add(System.FormattableString.Invariant($"{variant},{240/stride},{z:F2},{x:F2},{speed:F1},{reference:F5},{logic:F5},{(allowed?logic:-1):F5},{point:F5},{sweep:F5},{early:F5},{angular:F5},{linearGap:F6},{angularGap:F6},{trueGap:F6}"));
            }
        }
    }

    void ResearchStep(int mode,Vector3 aim,float dt){
                if(mode==0)AdvanceDuel(Vector3.zero,aim,dt);
                else{
                    float remaining=dt;
                    while(remaining>0&&!End){
                        if(freeze>0){
                            float consumed=Min(freeze,remaining);
                            freeze-=consumed;remaining-=consumed;
                        }else{
                            float step=Min(remaining,1f/120);
                            Simulate(Vector3.zero,aim,step);remaining-=step;
                        }
                    }
                }
    }
    void MeasureCancel(){
        var rows=new List<string>{"mode,hz,phase,cancel,offset,issued,outcome,at"};
        foreach(int mode in new[]{0,1,2,3})
        foreach(int hz in new[]{30,60,90,120,144,240})
        for(int phase=0;phase<4;phase++)
        foreach(string cancel in new[]{"defend","roll","both"})
        foreach(int offset in new[]{0,10,40,80,120,140,160,180,200}){
            common=false;ResetFight();ResetDefense();
            hero.pos=Vector3.zero;guard.pos=Vector3.forward*1.95f;
            hero.Face(Vector3.forward);guard.Face(Vector3.back);
            hero.velocity=hero.momentum=hero.knock=Vector3.zero;
            guard.StartMove(Move.Stun);delay=99;freeze=0;pending=Move.Idle;stamina=100;
            combo=1;hero.StartMove(Move.Light);
            string outcome="none";double issued=-1,at=-1;
            bool queued=false;
            for(int i=0;i<hz;i++){
                double end=(i+(phase+1)*.25)*1000/hz;
                float dt=i==0?(phase+1)*.25f/hz:1f/hz;
                if(!queued && end>=380){
                    Queue(Move.Heavy,Vector3.zero);buffer=.33f;queued=true;
                }
                if(issued<0 && end>=380+offset){
                    issued=end;
                    if(cancel!="roll")MouseActions(false,false,true,true,dt);
                    if(cancel!="defend"){Queue(Move.Roll,Vector3.right);if(mode>=2)buffer=mode==2?.21f:.24f;}
                }
                ResearchStep(mode,Vector3.forward,dt);
                if(hero.move==Move.Heavy || hero.move==Move.Roll || hero.move==Move.Block){
                    outcome=hero.move.ToString();at=end;break;
                }
            }
            rows.Add(System.FormattableString.Invariant($"{mode},{hz},{phase},{cancel},{offset},{issued:F3},{outcome},{at:F3}"));
        }
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Cancel.csv",rows);
    }
    void MeasureQueueClock(){
        var rows=new List<string>{"mode,pattern,phase,press,duration,command,at,paused,started,startAt,clipped"};
        int[][] rhythms={new[]{10},new[]{20},new[]{40},new[]{10,30,15,25},new[]{10,10,50,10},new[]{10,10,100,10}};
        for(int mode=0;mode<7;mode++)
        for(int pattern=0;pattern<rhythms.Length;pattern++)
        for(int phase=0;phase<4;phase++)
        foreach(int press in new[]{10,40,80,135,155,170,185,205,250,330})
        foreach(int duration in new[]{20,245,255,260,265,280}){
            common=false;ResetFight();ResetDefense();
            hero.pos=Vector3.zero;guard.pos=Vector3.forward*1.95f;
            hero.Face(Vector3.forward);guard.Face(Vector3.back);
            hero.velocity=hero.momentum=hero.knock=Vector3.zero;
            guard.StartMove(Move.Stun);
            delay=99;freeze=0;pending=Move.Idle;stamina=100;
            combo=1;hero.StartMove(Move.Light);
            int[] rhythm=rhythms[pattern];
            int time=0,at=-1,startAt=-1,clipped=0;
            string command="none",started="none";
            bool paused=false;
            for(int i=0;time<6000;i++){
                int ticks=5*rhythm[(i+phase)%rhythm.Length];
                if(i==0)ticks=Max(1,ticks*(phase+1)/4);
                int old=time;
                time+=ticks;
                int dt=Min(ticks,360);
                clipped+=ticks-dt;
                // 6000 ticks per second. Mode 2 resolves the event duration exactly,
                // preserving delivery once per frame and the simulation time cap.
                if(mode>=2){
                    int due=Min(press+duration,press+260)*6;
                    if(old<due && time>=due){
                        Queue(duration>=260?Move.Heavy:Move.Light,Vector3.zero);
                        if(mode>=3 && pending==Move.Heavy && hero.move==Move.Light)
                            buffer=mode==3?.22f:mode==4?.26f:.33f;
                    }
                }else MouseActions(old<press*6&&time>=press*6,time>=press*6&&time<(press+duration)*6,false,false,dt/6000f);
                if(pending!=Move.Idle && at<0){command=pending.ToString();at=time;paused=freeze>0;}
                if(mode==6 && pending==Move.Heavy && time-(press+260)*6>1560)
                    pending=Move.Idle;
                ResearchStep(mode,Vector3.forward,dt/6000f);
                if(hero.move==Move.Heavy||combo==2){
                    started=hero.move==Move.Heavy?"heavy":"chain";startAt=time;break;
                }
                if(at>=0 && pending==Move.Idle && hero.move==Move.Light && combo==1 && hero.age<.09f && time>3000){
                    started="restart";startAt=time;break;
                }
            }
            rows.Add($"{mode},{pattern},{phase},{press},{duration},{command},{at},{(paused?1:0)},{started},{startAt},{clipped}");
        }
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/QueueClock.csv",rows);
    }
    void MeasureExternalDefense(){
        var rows=new List<string>{"mode,hz,phase,press,release,first,second,result,hp,queued,consumed"};
        foreach(int mode in new[]{0,1,2,3,4})
        foreach(int hz in new[]{30,60,90,120,144,240})
        for(int phase=0;phase<4;phase++)
        foreach(int press in new[]{485,510,540,560,820,840,860,865,870,880,920,960,990,1000,1010,1020,1030}){
            common=false;ResetFight();ResetDefense();
            hero.pos=Vector3.zero;guard.pos=Vector3.forward*1.85f;
            hero.Face(Vector3.forward);guard.Face(Vector3.back);
            hero.velocity=hero.momentum=hero.knock=Vector3.zero;
            delay=99;freeze=0;pending=Move.Idle;stamina=100;
            guard.StartMove(Move.Flurry);
            int release=press+24;
            double wall=0;
            float first=-1,second=-1,queued=-1,consumed=-1;
            string result="missing";
            int[] events={390,430,press,release};
            int cursor=0;
            for(int i=0;i<hz*2 && guard.move==Move.Flurry;i++){
                double end=(i+(phase+1)*.25)/hz;
                int index=pulse;
                var aim=(guard.pos-hero.pos).normalized;
                if(mode>=2){
                    double now=wall;
                    while(cursor<(mode==4?2:events.Length) && events[cursor]<=end*1000+1e-6){
                        double when=events[cursor]*.001;
                        if(when>now)ResearchStep(1,aim,(float)(when-now));
                        if(mode!=3||cursor<2)MouseActions(false,false,cursor%2==0,cursor%2==0,0);
                        if(mode==2 && cursor==2)queued=(float)when;
                        cursor++;now=when;
                    }
                    if(end>now)ResearchStep(1,aim,(float)(end-now));
                }else{
                    bool down=false;
                    while(cursor<events.Length && events[cursor]<=end*1000+1e-6){
                        if(cursor==2)queued=(float)end;
                        if(cursor%2==0)down=true;
                        cursor++;
                    }
                    MouseActions(false,false,down,cursor%2==1,(float)(end-wall));
                    ResearchStep(mode,aim,(float)(end-wall));
                }
                wall=end;
                if(queued>=0 && !parryTap && consumed<0)consumed=(float)wall;
                if(guard.hit && index==0 && first<0)first=(float)wall;
                if(guard.hit && index==1){
                    second=(float)wall;
                    result=hero.hp<100?"damage":feedbackTime>0?feedback:"other";
                    break;
                }
            }
            rows.Add(System.FormattableString.Invariant($"{mode},{hz},{phase},{press},{release},{first:F6},{second:F6},{result},{hero.hp},{queued:F6},{consumed:F6}"));
        }
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/ExternalDefense.csv",rows);
    }
    void MeasureFlurryClock(){
        var rows=new List<string>{"mode,hz,lead,phase,pulse,at,action,hp,posture,enemy"};
        foreach(int mode in new[]{0,1,2,3})
        foreach(int hz in new[]{30,60,90,120,144,240})
        foreach(int lead in new[]{-1,20,80,145,160,175})
        for(int phase=0;phase<4;phase++){
            common=false;ResetFight();ResetDefense();
            hero.pos=Vector3.zero;guard.pos=Vector3.forward*1.85f;
            hero.Face(Vector3.forward);guard.Face(Vector3.back);
            hero.velocity=hero.momentum=hero.knock=Vector3.zero;
            delay=99;freeze=0;pending=Move.Idle;stamina=100;
            guard.StartMove(Move.Flurry);blocking=true;
            float wall=0;
            int tapped=-1,logged=-1;
            for(int i=0;i<4*hz && guard.move==Move.Flurry;i++){
                float dt=(i==0?(phase+1)*.25f:1f)/hz;
                int index=pulse;
                if(mode<2 && lead>=0 && tapped!=index && guard.age>=Stats(guard).wind-lead*.001f){
                    parryTap=true;tapped=index;
                }
                float before=hero.hp;
                if(mode<2)ResearchStep(mode,(guard.pos-hero.pos).normalized,dt);
                else{
                    var aim=(guard.pos-hero.pos).normalized;
                    float left=dt;
                    while(left>0&&!End){
                        if(freeze>0){
                            float used=Min(freeze,left);
                            freeze-=used;left-=used;
                            continue;
                        }
                        if(lead>=0 && guard.move==Move.Flurry && tapped!=pulse && guard.age>=Stats(guard).wind-lead*.001f){
                            parryTap=true;tapped=pulse;
                        }
                        float step=Min(left,1f/120);
                        Simulate(Vector3.zero,aim,step);left-=step;
                        if(mode==2 && freeze>0)break;
                    }
                }
                wall+=dt;
                if(guard.hit && logged!=index){
                    string action=hero.hp<before?"damage":feedbackTime>0?feedback:"other";
                    rows.Add(System.FormattableString.Invariant($"{mode},{hz},{lead},{phase},{index},{wall:F6},{action},{hero.hp},{hero.posture:F3},{guard.posture:F3}"));
                    logged=index;
                }
            }
            rows.Add(System.FormattableString.Invariant($"{mode},{hz},{lead},{phase},-1,{wall:F6},end,{hero.hp},{hero.posture:F3},{guard.posture:F3}"));
        }
        common=false;
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/FlurryClock.csv",rows);
    }
    void MeasureImpactClock(){
        var rows=new List<string>{"mode,hz,variant,angle,phase,hit,damage,turn,age,freeze,discard,resume,ageAtResume"};
        foreach(int mode in new[]{0,1})
        foreach(int hz in new[]{30,60,90,120,144,240})
        foreach(int variant in new[]{1,2,3,4})
        foreach(int angle in new[]{0,45,90})
        for(int phase=0;phase<4;phase++){
            common=false;ResetFight();ResetDefense();
            Vector3 aim=Quaternion.Euler(0,angle,0)*Vector3.forward;
            hero.pos=Vector3.zero;guard.pos=aim*1.95f;
            hero.Face(Vector3.forward);guard.Face(-aim);
            guard.StartMove(Move.Stun);
            hero.velocity=hero.momentum=hero.knock=Vector3.zero;
            delay=99;freeze=0;pending=Move.Idle;stamina=100;
            combo=variant==4?0:variant;
            hero.StartMove(variant==4?Move.Heavy:Move.Light);
            float hp=guard.hp,wall=0,age=-1,pause=-1,discard=-1,resume=-1,after=-1,turn=0;
            for(int i=0;i<hz;i++){
                float dt=(i==0?(phase+1)*.25f:1f)/hz;
                ResearchStep(mode,aim,dt);
                wall+=dt;
                Pose(hero);Pose(guard);
                if(age<0){
                    turn=Vector3.Angle(Vector3.forward,hero.root.forward);
                    if(guard.hp<hp){
                        age=hero.age;pause=freeze;discard=wall-age;
                    }else if(hero.move==Move.Idle)break;
                }else if(hero.age>age+.00001f){
                    resume=wall;after=hero.age;break;
                }
            }
            rows.Add(System.FormattableString.Invariant($"{mode},{hz},{variant},{angle},{phase},{(age>=0?1:0)},{hp-guard.hp},{turn:F3},{age:F6},{pause:F6},{discard:F6},{resume:F6},{after:F6}"));
        }
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/ImpactClock.csv",rows);
    }
    void MeasureBladeArc(){
        MeasureCancel();
        MeasureQueueClock();
        MeasureExternalDefense();
        MeasureFlurryClock();
        MeasureImpactClock();
        var mobile=new List<string>{"attack,hz,z,x,speed,reference,logic,filter,point,sweep,early,angular,linearGap,angularGap,trueGap"};
        var output=new List<string>{"attack,hz,deg,range,reach,firstLogicMs,firstVisualMs,nearestActive,nearestAll,msAtNearest"};
        foreach(int hz in new[]{60,120,240})for(int variant=1;variant<=4;variant++){
            ResetFight();hero.pos=Vector3.zero;guard.pos=new Vector3(5,0,-4);
            hero.Face(Vector3.forward);hero.velocity=hero.momentum=hero.knock=Vector3.zero;
            hero.recoil=0;hero.step=0;hero.blendTime=0;
            Pose(hero);
            combo=variant==4?0:variant;
            hero.StartMove(variant==4?Move.Heavy:Move.Light);
            var a=Stats(hero);
            var frames=new List<ProbeFrame>();
            float dt=1f/hz;
            for(int n=1;n<2*hz;n++){
                Tick(hero,guard,dt);
                if(hero.move==Move.Idle)break;
                Pose(hero);
                float t=hero.age-a.wind;
                frames.Add(new ProbeFrame{
                    root=hero.pos,forward=hero.root.forward,age=hero.age,
                    basePoint=hero.arm.TransformPoint(Vector3.forward*.54f),
                    tip=hero.arm.TransformPoint(Vector3.forward*1.91f),
                    active=t>=0&&t-dt<a.active
                });
            }
            if(frames.Count==0||hero.hit)throw new System.Exception("Blade probe state");
            if(hz==240)MeasureCrossings(frames,variant,a,mobile);
            for(int angle=-90;angle<=90;angle+=10)for(int cm=140;cm<=320;cm+=10){
                var target=Quaternion.Euler(0,angle,0)*Vector3.forward*(cm*.01f);
                float logical=-1,visual=-1,min=100,all=100,nearest=0;
                foreach(var frame in frames){
                    var d=target-frame.root;
                    float gap=Separation(frame,target);
                    if(gap<all){all=gap;nearest=frame.age*1000;}
                    if(!frame.active)continue;
                    min=Min(min,gap);
                    if(visual<0&&gap<=.39f)visual=frame.age*1000;
                    if(logical<0&&d.magnitude<=a.reach&&Vector3.Dot(frame.forward,d.normalized)>=a.cos)logical=frame.age*1000;
                }
                output.Add(System.FormattableString.Invariant($"{variant},{hz},{angle},{cm},{a.reach:F2},{logical:F2},{visual:F2},{min:F4},{all:F4},{nearest:F2}"));
            }
        }
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Crossings.csv",mobile);
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/BladeArc.csv",output);
    }
}
#endif













