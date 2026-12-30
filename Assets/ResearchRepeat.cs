#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
public partial class Sanctuary {
    bool repeatProbe;
    int repeatStart,repeatEnd,repeatExpiry,repeatLock;
    void RepeatClock(bool tap,bool available){
        if(tap&&available){
            mistimed=repeatStart<repeatLock?Mathf.Min(3,mistimed+1):0;
            repeatExpiry=repeatStart+Mathf.RoundToInt(ChronoSecond*ParryWindow*Mathf.Pow(.60f,mistimed));
            repeatLock=repeatStart+ChronoSecond/2;
        }
        if(!available||pending!=Move.Idle||leftDown)repeatExpiry=0;
        parryTime=Mathf.Max(0,repeatExpiry-repeatEnd)/(float)ChronoSecond;
        parryLock=Mathf.Max(0,repeatLock-repeatEnd)/(float)ChronoSecond;
    }
    string RepeatHit(){
        bool perfect=parryTime>0;
        bool defended=Deflect(Vector3.back);

        return !defended?"open":perfect?"perfect":"block";
    }
    public void MeasureRepeat(){
        var rows=new List<string>{"mode,hz,prior,gap,lead,action,penalty,first,second,third"};
        try{
            foreach(int mode in new[]{0,1})
            foreach(int hz in new[]{120,240,480})
            for(int prior=0;prior<=4;prior++)
            foreach(int gap in new[]{120,499,500,501})
            foreach(int lead in new[]{30,34,35,57,58,95,96,97,159,160,161})
            foreach(string action in new[]{"hold","release","interrupt"}){
                if(!StartTiming())throw new System.Exception("Arena busy");
                guard.StartMove(Move.Flurry);pulse=0;
                hero.Face(Vector3.forward);
                repeatProbe=mode==1;repeatStart=repeatEnd=repeatExpiry=repeatLock=0;
                void Span(int ms,bool press,bool held){
                    int target=repeatEnd+ms*720;
                    while(repeatEnd<target){
                        repeatStart=repeatEnd;
                        repeatEnd=System.Math.Min(target,repeatStart+ChronoSecond/hz);
                        float dt=(repeatEnd-repeatStart)/(float)ChronoSecond;
                        MouseActions(false,false,press,held,dt);
                        UpdateDefense(dt);
                        press=false;
                    }
                }
                for(int i=0;i<prior;i++){Span(12,true,true);Span((i==prior-1?gap:120)-12,false,false);}
                Span(12,true,true);
                int penalty=mistimed;
                if(action=="interrupt")hero.StartMove(Move.Hurt);
                Span(4,false,action=="hold");
                if(action=="interrupt")hero.StartMove(Move.Idle);
                Span(lead-16,false,action=="hold");
                string first=RepeatHit();
                Span(10,false,action=="hold");
                string second=RepeatHit();
                Span(8,false,false);
                Span(110,true,true);
                string third=RepeatHit();
                rows.Add($"{mode},{hz},{prior},{gap},{lead},{action},{penalty},{first},{second},{third}");
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Repeat.csv",rows);
            Debug.Log($"REPEAT PASS {rows.Count-1}");
        }finally{repeatProbe=false;EndTiming();}
    }
}
#endif
