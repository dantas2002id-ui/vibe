#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;

public partial class Sanctuary {
    // A sampled boundary trial. The incoming strike is injected only on a
    // separate replay after the outer frame has been simulated.
    struct ProtectionSample {
        public int roll,first,end;
        public float issued,rollTime,firstTime,endTime,hitTime;
        public bool queued,started;
    }
    ProtectionSample ProtectionRun(int mode,int hz,int phase,bool committed,bool hit,int press,
            int inject,List<string> probes,string edge,bool troll=false){
        common=false;ResetFight();ResetDefense();
        hero.pos=Vector3.zero;guard.pos=Vector3.forward*(hit?1.95f:6f);
        hero.Face(Vector3.forward);guard.Face(Vector3.back);
        hero.velocity=hero.momentum=hero.knock=Vector3.zero;
        guard.velocity=guard.momentum=guard.knock=Vector3.zero;
        guard.StartMove(Move.Stun);delay=99;freeze=0;pending=Move.Idle;stamina=100;
        combo=1;hero.StartMove(committed?Move.Heavy:Move.Light);
        var r=new ProtectionSample{roll=-1,first=-1,end=-1,rollTime=-1,firstTime=-1,endTime=-1,issued=-1,hitTime=-1};
        int hp=guard.hp;
        for(int i=0;i<2*hz;i++){
            float clock=(4*i+phase+1)*250f/hz;
            float dt=i==0?(phase+1)*.25f/hz:1f/hz;
            if(!committed&&!r.queued&&clock>=380){
                Queue(Move.Heavy,Vector3.zero);r.queued=true;
            }
            if(r.issued<0 && clock>=press){
                r.issued=clock;
                Queue(Move.Roll,Vector3.right);
                if(mode==2)buffer=.21f;
            }
            ResearchStep(mode,Vector3.forward,dt);
            if(guard.hp<hp && r.hitTime<0)r.hitTime=clock;
            if(!committed && hero.move==Move.Heavy)r.started=true;
            if(hero.move==Move.Roll && r.roll<0){r.roll=i;r.rollTime=clock;}
            if(Safe && r.first<0){r.first=i;r.firstTime=clock;}
            if(!Safe && r.first>=0 && r.end<0){r.end=i;r.endTime=clock;}
            if(i==inject){
                bool safe=Safe;
                float age=hero.age;
                int life=hero.hp;
                // A common attacker at known range removes the troll fist
                // geometry as a confound. Tick evaluates the real damage gate.
                common=!troll;
                guard.pos=hero.pos+Vector3.forward*1.45f;
                guard.Face(Vector3.back);
                guard.StartMove(Move.Heavy);
                guard.age=Stats(guard).wind-.002f;
                Tick(guard,hero,.004f);
                probes.Add(Invariant($"{mode},{hz},{phase},{committed},{hit},{press},{edge},{clock:F4},{age:F6},{safe},{guard.hit},{life-hero.hp}"));
                if(!guard.hit||safe!=(life==hero.hp))throw new System.Exception("Protection probe "+edge);
                return r;
            }
            if(r.end>=0||clock>1650)break;
        }
        if(inject>=0)throw new System.Exception("Missed probe");
        return r;
    }
    public void MeasureProtection(){
        checking=true;
        var rows=new List<string>{"mode,hz,phase,committed,hit,press,issued,impact,heavyStarted,roll,firstSafe,firstUnsafe"};
        var probes=new List<string>{"mode,hz,phase,committed,hit,press,edge,time,age,safe,contact,damage"};
        var trollProbes=new List<string>{probes[0]};
        foreach(int mode in new[]{0,1,2})foreach(int hz in new[]{30,60,90,120,144,240})
        for(int phase=0;phase<4;phase++)foreach(bool committed in new[]{false,true})foreach(bool hit in new[]{false,true}){
            bool tested=false;
            int start=committed?760:380;
            for(int press=start;press<=start+300;press+=10){
                var r=ProtectionRun(mode,hz,phase,committed,hit,press,-1,probes,"");
                if(hit!=(r.hitTime>=0)||r.issued<0||r.roll>=0&&(r.first<=r.roll||r.end<=r.first))
                    throw new System.Exception(Invariant($"Fixture {mode} {hz} {committed} {hit} {press} hit={r.hitTime} roll={r.roll} first={r.first} end={r.end}"));
                rows.Add(Invariant($"{mode},{hz},{phase},{committed},{hit},{press},{r.issued:F4},{r.hitTime:F4},{r.started},{r.rollTime:F4},{r.firstTime:F4},{r.endTime:F4}"));
                if(tested||r.roll<0)continue;
                tested=true;
                void Probe(int frame,string edge){
                    ProtectionRun(mode,hz,phase,committed,hit,press,frame,probes,edge);
                    ProtectionRun(mode,hz,phase,committed,hit,press,frame,trollProbes,edge,true);
                }
                Probe(r.roll,"roll");Probe(r.first-1,"before");Probe(r.first,"first");Probe(r.end-1,"last");Probe(r.end,"after");
            }
        }
        const string dir="Docs/TechnicalResearch/ComparativeResults/";
        File.WriteAllLines(dir+"Protection.csv",rows);
        File.WriteAllLines(dir+"ProtectionEdges.csv",probes);
        File.WriteAllLines(dir+"TrollEdges.csv",trollProbes);
        checking=false;
        Debug.Log($"PROTECTION PASS {rows.Count-1} {probes.Count-1}");
    }
}
#endif
