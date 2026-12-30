#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;
using UnityEngine;

public partial class Sanctuary {
    int clockRule,clockCalls;
    Vector3 clockTravel;
    static float TrialRange(Move attack,int slot){
        float origin=attack==Move.Rush?4.95f:attack==Move.Thrust?2.75f:1.45f;
        return origin+.22f*slot;
    }
    int ClockStrike(Move attack,float distance,bool left,int hz,int phase,int down,out string result,float angle=0){
        if(!StartTiming())throw new System.Exception("Invalid arena state");
        trollLeft=left;pulse=0;
        guard.pos=Vector3.forward*distance;
        guard.Face(Quaternion.Euler(0,angle,0)*Vector3.back);
        guard.StartMove(attack);
        clockCalls=0;
        int now=0,step=ChronoSecond/hz;
        int edge=down<0?int.MaxValue:down*720;
        bool held=false;
        result=null;
        while(now<ChronoSecond&&guard.move==attack&&pulse==0){
            int end=now+(now==0&&phase!=0?step*phase/8:step);
            while(now<end){
                if(now==edge){
                    TimingInput(true);
                    held=true;edge=int.MaxValue;
                }
                int until=System.Math.Min(end,edge);
                if(clockRule!=0){
                    // A single additional sample at the beginning of the legal contact interval.
                    int open=470*720+7;
                    if(now<open&&until>open)until=open;
                    if(clockRule==2&&now>=open&&now<574*720)until=System.Math.Min(until,now+ChronoSecond/480);
                    if(clockRule>=3){
                        const int last=574*720-7;
                        if(now>=last){result="MISS";return -1;}
                        until=System.Math.Min(until,last);
                        if(clockRule==5||(clockRule==4||clockRule==7)&&now>=open)
                            until=System.Math.Min(until,now+ChronoSecond/480);
                    }
                }
                clockCalls++;
                if(clockTravel==Vector3.zero)result=StepTiming((until-now)/(float)ChronoSecond,held);
                else{
                    float dt=(until-now)/(float)ChronoSecond;
                    MouseActions(false,false,false,false,dt);
                    if(clockRule==6||clockRule==7){
                        // Constant command from rest only. Integrate the ramp up to cruise.
                        Vector3 change=clockTravel*4.6f-hero.velocity;
                        float ramp=Mathf.Min(dt,change.magnitude/43f);
                        hero.pos-=change.normalized*(.5f*43f*ramp*ramp);
                    }
                    AdvanceDuel(clockTravel,guard.pos-hero.pos,dt);
                    if(guard.hit)result="DANO";
                }
                now=until;
                if(result!=null)return now;
                if(guard.move!=attack||pulse>0)break;
            }
        }
        result="MISS";
        return -1;
    }
    public void MeasureMovingContact(bool bounds=false,bool analytic=false){
        var rows=new List<string>{"id,path,start,angle,speed,hz,phase,rule,contact,calls,x,z,hp"};
        bool prior=trollLeft;
        try{
            for(int id=0;id<(analytic?384:bounds?256:128);id++){
                var rng=new System.Random(90013+id*2531);
                float range=1.2f+(float)rng.NextDouble()*1.7f;
                float angle=-30+60*(float)rng.NextDouble();
                float speed=.15f+.33f*(float)rng.NextDouble();
                foreach(var path in new[]{"left","right","close","retreat"}){
                    clockTravel=speed*(path=="left"?Vector3.left:path=="right"?Vector3.right:path=="close"?Vector3.forward:Vector3.back);
                    foreach(int hz in bounds?new[]{120,2000,4000}:new[]{120,1000,2000})
                    for(int phase=0;phase<(hz==120?8:1);phase+=2)
                    foreach(int rule in analytic?(hz==120?new[]{3,5,6,7}:new[]{3}):bounds?(hz==120?new[]{0,1,3,4,5}:new[]{3}):(hz==120?new[]{0,1}:new[]{0})){
                        clockRule=rule;
                        int at=ClockStrike(Move.Flurry,range,false,hz,phase,-1,out _,angle);
                        if((at>=0)!=(hero.hp<MaxHeroLife))throw new System.Exception("Unconfirmed contact");
                        rows.Add(Invariant($"{id},{path},{range:R},{angle:R},{speed:R},{hz},{phase},{rule},{at},{clockCalls},{hero.pos.x:R},{hero.pos.z:R},{hero.hp}"));
                    }
                }
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/"+(analytic?"RampContact":bounds?"WindowBounds":"MovingContact")+".csv",rows);
            Debug.Log(analytic?$"RAMPTEST PASS {rows.Count-1}":bounds?$"BOUNDS PASS {rows.Count-1}":$"MOVING PASS {rows.Count-1}");
        }finally{clockRule=0;clockTravel=Vector3.zero;EndTiming();trollLeft=prior;}
    }
    public void MeasureMicro(){
        var rows=new List<string>{"id,offsetMm,speed,hz,rule,contact,x,z,hp"};
        bool prior=trollLeft;
        try{
            foreach(int id in new[]{262,296}){
                var rng=new System.Random(90013+id*2531);
                float range=1.2f+(float)rng.NextDouble()*1.7f;
                float angle=-30+60*(float)rng.NextDouble();
                float speed=.15f+.33f*(float)rng.NextDouble();
                clockTravel=speed*(id==262?Vector3.back:Vector3.right);
                for(int offset=-10;offset<=10;offset++)
                foreach(int hz in new[]{120,480,1000,2000,4000})
                foreach(int rule in new[]{3,6,7}){
                    clockRule=rule;
                    int at=ClockStrike(Move.Flurry,range+offset*.0001f,false,hz,0,-1,out _,angle);
                    rows.Add(Invariant($"{id},{offset*.1f:F1},{speed:R},{hz},{rule},{at},{hero.pos.x:R},{hero.pos.z:R},{hero.hp}"));
                }
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Micro.csv",rows);
            Debug.Log($"MICRO PASS {rows.Count-1}");
        }finally{clockRule=0;clockTravel=Vector3.zero;EndTiming();trollLeft=prior;}
    }
    public void MeasureOnset(){
        var rows=new List<string>{"zone,cm,halfDegrees,hz,phase,rule,contact,calls,result"};
        bool prior=trollLeft;
        try{
            for(int zone=0;zone<2;zone++)
            for(int offset=-8;offset<=8;offset++)
            for(int extra=-6;extra<=6;extra++){
                int cm=(zone==0?145:245)+offset;
                int angle=(zone==0?-48:-24)+extra;
                foreach(int hz in new[]{120,1000,2000})
                for(int phase=0;phase<(hz==120?8:1);phase+=2)
                for(int rule=0;rule<(hz==120?3:1);rule++){
                    clockRule=rule;
                    int at=ClockStrike(Move.Flurry,cm*.01f,false,hz,phase,-1,out var outcome,angle*.5f);
                    rows.Add(Invariant($"{zone},{cm},{angle},{hz},{phase},{rule},{at},{clockCalls},{outcome}"));
                }
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Onset.csv",rows);
            Debug.Log($"ONSET PASS {rows.Count-1}");
        }finally{clockRule=0;EndTiming();trollLeft=prior;}
    }
    public void MeasureFringe(){
        var rows=new List<string>{"attack,distance,angle,hz,phase,windMs,contact,result"};
        bool prior=trollLeft;
        try{
            foreach(var attack in new[]{Move.Heavy,Move.Rush,Move.Thrust,Move.Flurry}){
                int wind=Mathf.RoundToInt(BrawlTiming(attack).wind*1000);
                int start=attack==Move.Rush?440:attack==Move.Thrust?210:105;
                for(int i=0;i<=32;i++){
                    float distance=(start+5*i)*.01f;
                    for(int angle=-24;angle<=24;angle+=6){
                        foreach(int rate in new[]{120,240,1000}){
                            for(int phase=0;phase<(rate==1000?1:8);phase+=2){
                                int at=ClockStrike(attack,distance,false,rate,phase,-1,out var outcome,angle);
                                rows.Add(Invariant($"{attack},{distance:F2},{angle},{rate},{phase},{wind},{at},{outcome}"));
                            }
                        }
                    }
                }
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Fringe.csv",rows);
            Debug.Log($"FRINGE PASS {rows.Count-1}");
        }finally{EndTiming();trollLeft=prior;}
    }
    public void MeasureStrikeClock(){
        var rows=new List<string>{"attack,slot,distance,left,hz,phase,reference,press,impact,result,hp,bossPressure,heroPressure"};
        var saved=trollLeft;
        try{
            foreach(var attack in new[]{Move.Heavy,Move.Rush,Move.Thrust,Move.Flurry})
            for(int slot=-1;slot<=3;slot++)
            foreach(bool left in new[]{false,true}){
                float distance=TrialRange(attack,slot);
                int basis=ClockStrike(attack,distance,left,1000,0,-1,out _);
                foreach(int hz in new[]{120,240,480,1000}){
                    int n=hz==1000?1:8;
                    for(int phase=0;phase<n;phase++){
                        for(int k=-1;k<26;k++){
                            if(k>=0&&basis<0)break;
                            int at=k<0?-1:basis/720+(k<13?k-166:k-19);
                            int contact=ClockStrike(attack,distance,left,hz,phase,at,out var result);
                            rows.Add(Invariant($"{attack},{slot},{distance:F3},{(left?1:0)},{hz},{phase},{basis},{at},{contact},{result},{hero.hp},{guard.posture:F3},{hero.posture:F3}"));
                        }
                    }
                }
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/StrikeClock.csv",rows);
            Debug.Log($"STRIKECLOCK PASS {rows.Count-1}");
        }finally{EndTiming();trollLeft=saved;}
    }
}
#endif
