#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;

public partial class Sanctuary {
    sealed class Encounter {
        public int rule,plans,eligible,extensions,starts,rush,priorRush,repeat,casts,fullStarts;
        public int frame,third=-1,response=-1,last=-1,longest,contacts,damage,parries,blocked,dodge;
        public float range,maxRadius;
        public bool used,repeatActive;
        public int nextAfter=-1;
        public int adjusted,rushHit,repeatHit,wall,repeatWall,repeatFar,repeatFarHit;
        public bool far;
        public int defense;
        public int firstAdjustment=-1;
        public float firstRadius;
        public Move contact;
        public Vector3[] history=new Vector3[24];
        public Vector3 movement;
    }
    Encounter encounter;
    sealed class RushTrace {
        public Vector3 start,axis,origin;
        public int frame,repeat,active,inRange,inCone,hit,safe,wall;
        public float gap,minRange=99,minFist=99,lateral,retreat,travel,heading;
    }
    RushTrace trace;
    List<string> traces;
    string duelKey;
    void TraceStart(Move attack){
        FlushTrace();
        if(attack!=Move.Rush)return;
        var d=hero.pos-guard.pos;
        trace=new RushTrace{start=hero.pos,origin=guard.pos,axis=guard.root.forward,
            frame=encounter.frame,repeat=encounter.repeatActive?1:0,wall=hero.pos.magnitude>6.95f?1:0,
            gap=d.magnitude,heading=Vector3.SignedAngle(guard.root.forward,d,Vector3.up)};
    }
    void TraceActive(Vector3 delta,Strike stats){
        if(trace==null)return;
        var r=trace;
        if(r.active++==0){
            var d=hero.pos-r.start;
            r.retreat=Vector3.Dot(d,r.axis);
            r.lateral=Vector3.Dot(d,Vector3.Cross(Vector3.up,r.axis));
            r.travel=Vector3.Dot(guard.pos-r.origin,r.axis);
        }
        r.minRange=Mathf.Min(r.minRange,delta.magnitude);
        if(delta.magnitude>stats.reach)return;
        r.inRange++;
        if(Vector3.Dot(guard.root.forward,delta.normalized)>=stats.cos)r.inCone++;
    }
    void FlushTrace(){
        var r=trace;
        if(r==null)return;
        traces.Add(Invariant($"{duelKey},{r.frame},{r.repeat},{r.wall},{r.gap:F4},{r.heading:F4},{r.active},{r.inRange},{r.inCone},{r.minRange:F4},{r.minFist:F5},{r.lateral:F4},{r.retreat:F4},{r.travel:F4},{Mathf.Min(1,r.hit)},{r.safe},{(r.hit==2?1:0)},{(r.hit==3?1:0)}"));
        trace=null;
    }
    float EncounterRange(float normal){
        var e=encounter;
        if(plannedStrike!=Move.Rush||lastStrike!=Move.Rush)return normal;
        if(e.rule==17&&hero.pos.magnitude<=DuelRadius-.15f)return normal;
        if(e.rule>=11){
            Vector3 axis=(hero.pos-guard.pos).normalized;
            float away=Mathf.Max(0,Vector3.Dot(e.movement,axis));
            float across=Mathf.Abs(Vector3.Dot(e.movement,Vector3.Cross(Vector3.up,axis)));
            float cap=e.rule==12?4.25f:Mathf.Clamp(normal-.73f*away-.35f*across,3.65f,normal);
            if(e.rule==13||e.rule==17)cap=Mathf.Min(cap,4.65f);
            float d=Vector3.Distance(hero.pos,guard.pos);
            if(d>cap&&d<=normal){
                if(e.firstAdjustment<0){e.firstAdjustment=e.frame;e.firstRadius=hero.pos.magnitude;}
                e.adjusted++;
            }
            return cap;
        }
        if((e.rule!=8&&e.rule!=9)||MagePressure<=0)return normal;
        float limit=e.rule==8?4.6f:3.65f;
        float gap=Vector3.Distance(hero.pos,guard.pos);
        if(gap>limit&&gap<=normal)e.adjusted++;
        return limit;
    }
    void ReviewClosing(float distance,float dt){
        var e=encounter;
        if(plannedStrike==Move.Idle){
            e.plans=1;e.range=distance;e.used=false;
            return;
        }
        if(planLife>dt && !(plannedStrike==Move.Rush&&distance<=2.35f))return;
        if(e.plans==1&&!e.used&&plannedStrike!=Move.Rush&&e.range-distance>.45f){
            float reach=plannedStrike==Move.Thrust?3.65f:plannedStrike==Move.Flurry?2.08f:2.35f;
            float eta=Mathf.Max(0,distance-reach)/PursuitSpeed;
            if(eta<=.8f){
                e.eligible++;
                if(e.rule==7){
                    e.extensions++;e.used=true;planLife=eta+.08f;return;
                }
            }
        }
        e.plans++;
    }
    void RecordOpening(Move attack){
        var e=encounter;
        e.starts++;
        e.repeatActive=lastStrike==Move.Rush&&attack==Move.Rush;
        TraceStart(attack);
        e.far=Vector3.Distance(hero.pos,guard.pos)>4.6f;
        if(e.repeatActive){
            if(e.far)e.repeatFar++;
            if(hero.pos.magnitude>6.95f)e.repeatWall++;
        }
        if(attack==Move.Rush)e.rush++;
        if(lastStrike==Move.Rush){
            e.priorRush++;
            if(attack==Move.Rush)e.repeat++;
        }
        if(e.third>=0&&e.nextAfter<0)e.nextAfter=e.frame-e.third;
        if(MagePressure>=1){
            e.fullStarts++;
            if(e.third>=0&&e.response<0)e.response=e.frame-e.third;
        }
        if(e.last>=0)e.longest=Mathf.Max(e.longest,e.frame-e.last);
        e.last=e.frame;
    }
    List<string> matched;
    public void MeasureMatched(bool partialRetreat=false,bool rim=false,bool space=false){
        checking=true;
        var saved=tactics;
        traces=new List<string>();
        matched=new List<string>{"seed,path,policy,third,hp,bossHp,x,z,bx,bz,move,age,plan,last,delay,prior,first,firstMove,touch,damage,starts,repeats,contacts,hits,adjusted,observed,endHp,endBoss"};
        try{
            var discard=new List<string>();
            if(rim)matched[0]+=",edgeFrames,firstAdjustment,radius";
            foreach(string path in rim?new[]{"retreat300","retreat420","retreat540","retreat720"}:partialRetreat?new[]{"retreat0","retreat60","retreat180","retreat720"}:new[]{"mage","weave","orbit"})
            for(int seed=rim?2501:partialRetreat?2101:1501;seed<=(rim?2628:partialRetreat?2228:1628);seed++)foreach(int policy in partialRetreat?new[]{0,16}:new[]{0,10,13,16})
                PlayEncounter(seed,path,policy,discard,rim,space);
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/"+(space?"Space":rim?"Rim":partialRetreat?"Retreat":"Matched")+".csv",matched);
            Debug.Log((space?"SPACE":rim?"RIM":partialRetreat?"RETREAT":"MATCHED")+$" PASS {matched.Count-1}");
        }finally{DuelRadius=DefaultDuelRadius;matched=null;trace=null;traces=null;encounter=null;checking=measuring=false;tactics=saved;}
    }
    public void MeasureEdgeOnly(){
        checking=true;
        var saved=tactics;
        traces=new List<string>();
        matched=new List<string>{"seed,path,policy,third,hp,bossHp,x,z,bx,bz,move,age,plan,last,delay,prior,first,firstMove,touch,damage,starts,repeats,contacts,hits,adjusted,observed,endHp,endBoss,edgeFrames,firstAdjustment,radius"};
        try{
            var discard=new List<string>();
            foreach(bool space in new[]{false,true})
            foreach(string path in new[]{"retreat300","retreat420","retreat540","retreat720"})
            for(int seed=3001;seed<=3192;seed++)
            foreach(int policy in new[]{0,16,17}){
                PlayEncounter(seed,path,policy,discard,true,space);
                if(space)matched[matched.Count-1]=matched[matched.Count-1].Replace("retreat","space");
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/EdgeOnly.csv",matched);
            Debug.Log($"EDGEONLY PASS {matched.Count-1}");
        }finally{DuelRadius=DefaultDuelRadius;matched=null;trace=null;traces=null;encounter=null;checking=measuring=false;tactics=saved;}
    }
    void PlayEncounter(int seed,string path,int rule,List<string> rows,bool rim=false,bool space=false){
        DuelRadius=DefaultDuelRadius;
        const float dt=1f/120;
        common=false;trollLeft=false;chill=0;
        StartPractice(seed);
        guard.pos=Vector3.forward*3.55f;hero.pos=Vector3.back*3.55f;
        hero.Face(Vector3.forward);guard.Face(Vector3.back);
        hero.momentum=guard.momentum=Vector3.zero;
        view=Vector3.forward;planLife=0;chainTime=0;
        duelKey=Invariant($"{seed},{path},{rule}");
        var e=encounter=new Encounter{rule=matched==null?rule:0};
        string snapshot=null;
        int beforeStarts=0,beforeRepeat=0,beforeContacts=0,beforeDamage=0;
        int first=-1,touch=-1,damage=-1;
        Move firstMove=Move.Idle;
        var rng=new System.Random(seed*319+93);
        int next=0,hold=0,swing=0,decisionIndex=0;
        float steer=0;
        int retreatFrames=path.StartsWith("retreat")?int.Parse(path.Substring(7)):-1;
        bool caster=retreatFrames>=0||path=="mage"||path=="weave"||path=="orbit";
        int frame=0;
        for(;frame<120*60&&!End;frame++){
            if(matched!=null&&e.third>=0&&frame-e.third>720)break;
            e.frame=frame;
            int slot=frame%e.history.Length;
            if(frame>=24)e.movement=(hero.pos-e.history[slot])*5;
            e.history[slot]=hero.pos;
            Vector3 diff=guard.pos-hero.pos;
            Vector3 aim=diff.normalized;
            Vector3 side=Vector3.Cross(Vector3.up,aim);
            bool press=false,defend=false;
            if(frame>=next){
                next=frame+rng.Next(44,74);
                double p=rng.NextDouble();
                steer=rng.NextDouble()<.5?-1:1;
                if(caster&&decisionIndex%4==0){
                    Queue(decisionIndex%12==4?Move.RayCast:Move.Ice,aim);
                }else if(p<.23){defend=true;hold=frame+46;}
                else if(p<.36){Queue(Move.Roll,side*steer);}
                else{press=true;swing=frame+(p>.85?37:9);}
                decisionIndex++;
            }
            MouseActions(press,frame<swing,defend,frame<hold,dt);
            var walk=retreatFrames>=0||path=="mage"?-aim:path=="cross"?(side*steer+.45f*aim).normalized:aim;
            if(retreatFrames>=0&&e.third>=0&&frame-e.third>retreatFrames)walk=side*steer;
            if(path=="weave")walk=frame%480<210?-aim:frame%480<390?aim:side*steer;
            if(path=="orbit")walk=(side*steer+aim*(frame%360<180?.35f:-.18f)).normalized;
            e.contact=Move.Idle;
            int hp=hero.hp;
            e.defense=0;
            AdvanceDuel(walk,diff,dt);
            if(hero.pos.magnitude>DuelRadius-.15f)e.wall++;
            if(e.contact!=Move.Idle){
                if(e.contact==Move.Rush){
                    trace.hit=guard.move==Move.Stun?2:guard.move==Move.Punish?3:1;
                    e.rushHit++;
                    if(e.repeatActive){e.repeatHit++;if(e.far)e.repeatFarHit++;}
                }
                e.contacts++;
                if(hero.hp<hp)e.damage++;
                else if(e.defense==2)e.parries++;
                else if(e.defense==1)e.blocked++;
                else e.dodge++;
            }
            if(matched!=null&&e.third>=0){
                int elapsed=frame-e.third;
                if(elapsed==0){
                    if(rim)e.wall=0;
                    if(space)DuelRadius=40;
                    snapshot=Invariant($"{hero.hp},{guard.hp},{hero.pos.x:R},{hero.pos.z:R},{guard.pos.x:R},{guard.pos.z:R},{guard.move},{guard.age:R},{plannedStrike},{lastStrike},{delay:R},{e.starts}");
                    beforeStarts=e.starts;beforeRepeat=e.repeat;beforeContacts=e.contacts;beforeDamage=e.damage;
                    e.rule=rule==16||rule==17?0:rule;
                }else{
                    if(first<0&&e.starts>beforeStarts){
                        first=elapsed;firstMove=lastStrike;
                        beforeContacts=e.contacts;beforeDamage=e.damage;
                        if(rule==16)e.rule=13;
                        if(rule==17)e.rule=17;
                    }
                    if(first>=0&&touch<0&&e.contacts>beforeContacts&&e.contact!=Move.Idle)touch=elapsed;
                    if(first>=0&&damage<0&&e.damage>beforeDamage&&hero.hp<hp&&e.contact!=Move.Idle)damage=elapsed;
                }
            }
            e.maxRadius=Mathf.Max(e.maxRadius,hero.pos.magnitude,guard.pos.magnitude);
        }
        rows.Add(Invariant($"{seed},{path},{rule},{frame},{hero.hp},{guard.hp},{e.eligible},{e.extensions},{e.starts},{e.rush},{e.priorRush},{e.repeat},{e.contacts},{e.damage},{e.parries},{e.blocked},{e.dodge},{e.longest},{e.casts},{e.third},{e.response},{e.fullStarts},{e.maxRadius:F5},{e.adjusted},{e.rushHit},{e.repeatHit},{e.wall},{e.repeatWall},{e.repeatFar},{e.repeatFarHit},{e.nextAfter}"));
        if(matched!=null){
            if(first<0){beforeContacts=e.contacts;beforeDamage=e.damage;}
            if(snapshot==null){
                beforeStarts=e.starts;beforeRepeat=e.repeat;
                snapshot=",,,,,,,,,,,";
            }
            matched.Add(Invariant($"{seed},{path},{rule},{e.third},{snapshot},{first},{firstMove},{touch},{damage},{e.starts-beforeStarts},{e.repeat-beforeRepeat},{e.contacts-beforeContacts},{e.damage-beforeDamage},{e.adjusted},{(e.third<0?0:frame-e.third-1)},{hero.hp},{guard.hp}"));
        }
        if(rim)matched[matched.Count-1]+=Invariant($",{e.wall},{(e.firstAdjustment<0?-1:e.firstAdjustment-e.third)},{e.firstRadius:R}");
        FlushTrace();
        encounter=null;
    }
    public void MeasureEncounters(){
        checking=true;
        traces=new List<string>{"seed,path,rule,frame,repeat,wall,gap,heading,active,inRange,inCone,minRange,minFist,lateral,retreat,travel,hit,safe,stun,punish"};
        var saved=tactics;
        var rows=new List<string>{"seed,path,rule,frames,hp,bossHp,eligible,extensions,starts,rush,priorRush,repeated,contacts,damaging,parries,blocks,other,maxGap,casts,third,response,pressureStarts,radius,adjusted,rushHit,repeatHit,wall,repeatWall,repeatFar,repeatFarHit,nextAfter"};
        try{
            foreach(string path in new[]{"advance","cross","mage"})
            for(int seed=401;seed<465;seed++){
                PlayEncounter(seed,path,0,rows);
                PlayEncounter(seed,path,7,rows);
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Encounters.csv",rows);
            var extra=new List<string>{rows[0]};
            for(int seed=401;seed<465;seed++){
                PlayEncounter(seed,"mage",8,extra);
                PlayEncounter(seed,"mage",9,extra);
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/EncounterRange.csv",extra);
            var paths=new List<string>{rows[0]};
            foreach(string path in new[]{"weave","orbit"})
            for(int seed=401;seed<465;seed++)foreach(int rule in new[]{0,7,8,9})
                PlayEncounter(seed,path,rule,paths);
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/EncounterPaths.csv",paths);
            var test=new List<string>{rows[0]};
            foreach(string path in new[]{"mage","weave","orbit"})
            for(int seed=701;seed<=764;seed++)foreach(int rule in new[]{10,9,8,7,0})
                PlayEncounter(seed,path,rule,test);
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/MemoryTrial.csv",test);
            var observe=new List<string>{rows[0]};
            foreach(string path in new[]{"mage","weave","orbit"})
            for(int seed=1001;seed<=1064;seed++)foreach(int rule in new[]{0,11,12,13})
                PlayEncounter(seed,path,rule,observe);
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Observed.csv",observe);
            Debug.Log($"OBSERVED PASS {observe.Count-1}");
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/RushTrace.csv",traces);
            Debug.Log($"RUSH PASS {traces.Count-1}");
            Debug.Log($"MEMORY PASS {test.Count-1}");
            Debug.Log($"PATHS PASS {paths.Count-1}");
            Debug.Log($"ENCOUNTER PASS {rows.Count-1}");
        }finally{trace=null;traces=null;encounter=null;checking=measuring=false;tactics=saved;}
    }
}
#endif
