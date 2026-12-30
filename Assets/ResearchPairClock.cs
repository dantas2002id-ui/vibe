#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
public partial class Sanctuary {
    bool pairAbsolute;
    int pairOrigin;
    public void MeasurePairClock(bool fine=false){
        pairAbsolute=false;
        var rows=new List<string>{"mode,hz,phase,initial,press,firstTime,first,pause,secondTime,second,penalty,hp"};
        bool old=trollLeft;
        try{
            foreach(int mode in new[]{0,1,2,3})
            foreach(int hz in new[]{120,240,480})
            for(int phase=0;phase<4;phase++)
            foreach(string initial in new[]{"perfect","held","open"})
            for(int sample=0;sample<(fine?123:91);sample++){
                int nominal=initial=="perfect"?1018:initial=="held"?977:981;
                int stamp=fine?720*(nominal-(sample/41==0?160:sample/41==1?96:0))+sample%41-20:(770+sample*3)*720;
                int press=fine?stamp:stamp/720;
                if(!StartTiming())throw new System.Exception("Arena busy");
                trollLeft=false;pulse=0;guard.StartMove(Move.Flurry);
                pairAbsolute=mode==3;pairOrigin=0;
                repeatProbe=mode>0;repeatStart=repeatEnd=repeatExpiry=repeatLock=0;
                int firstAt=(initial=="perfect"?390:initial=="held"?250:1500)*720;
                int up=600*720,down=stamp;
                int wall=0,paused=0,step=ChronoSecond/hz;
                int t1=-1,t2=-1,penalty=-1;
                string one="miss",two="miss";
                while(wall<ChronoSecond*12/10&&pulse<2&&t2<0){
                    int end=wall+(wall==0&&phase!=0?step*phase/4:step);
                    while(wall<end&&pulse<2&&t2<0){
                        int until=end;
                        if(wall<firstAt)until=System.Math.Min(until,firstAt);
                        if(wall<up)until=System.Math.Min(until,up);
                        if(wall<down)until=System.Math.Min(until,down);
                        bool held=(wall>=firstAt&&wall<up)||wall>=down;
                        MouseActions(false,false,wall==firstAt||wall==down,held,0);
                        if(freeze>0){
                            int freezeTicks=Mathf.RoundToInt(freeze*ChronoSecond);
                            int used=System.Math.Min(until-wall,freezeTicks);
                            freeze=(freezeTicks-used)/(float)ChronoSecond;
                            wall+=used;paused+=used;continue;
                        }
                        if(pairAbsolute){
                            var a=Stats(guard);
                            int origin=pairOrigin+paused;
                            int edge=origin+Mathf.RoundToInt(a.wind*ChronoSecond);
                            int finish=edge+Mathf.RoundToInt((a.active+a.recovery)*ChronoSecond);
                            if(edge>wall)until=System.Math.Min(until,edge);
                            if(finish>wall)until=System.Math.Min(until,finish);
                        }
                        if(mode==2&&guard.move==Move.Flurry){
                            var strike=Stats(guard);
                            int edge=Mathf.CeilToInt((strike.wind-guard.age)*ChronoSecond)+7;
                            if(edge>0&&!guard.hit)until=System.Math.Min(until,wall+edge);
                            int finish=Mathf.CeilToInt((strike.wind+strike.active+strike.recovery-guard.age)*ChronoSecond)+7;
                            if(finish>0)until=System.Math.Min(until,wall+finish);
                        }
                        repeatStart=wall-paused;repeatEnd=until-paused;
                        int hp=hero.hp,prior=pulse;
                        bool before=guard.hit;
                        Simulate(Vector3.zero,Vector3.forward,(until-wall)/(float)ChronoSecond);
                        if(prior!=pulse)pairOrigin=repeatEnd;
                        if(wall==down)penalty=mistimed;
                        wall=until;
                        if(!before&&guard.hit&&prior==pulse){
                            string outcome=hero.hp<hp?"damage":feedback=="PARRY"?"perfect":"block";
                            if(pulse==0){one=outcome;t1=wall;}
                            else{two=outcome;t2=wall;}
                        }
                    }
                }
                rows.Add($"{mode},{hz},{phase},{initial},{press},{t1},{one},{paused},{t2},{two},{penalty},{hero.hp}");
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/"+(fine?"PairFine":"PairClock")+".csv",rows);
            Debug.Log((fine?"PAIRFINE":"PAIRCLOCK")+$" PASS {rows.Count-1}");
        }finally{pairAbsolute=repeatProbe=false;EndTiming();trollLeft=old;}
    }
}
#endif
