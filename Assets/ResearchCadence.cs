#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;

public partial class Sanctuary {
    // 720000 units/s represents every test display period and integer millisecond exactly.
    const int ChronoSecond=720000;
    const int ChronoTick=ChronoSecond/120;
    static int DisplayInterval(int hz,int index){
        if(hz>0)return ChronoSecond/hz;
        switch(index%6){
            case 0:return ChronoSecond/120;
            case 1:return ChronoSecond/90;
            case 2:return ChronoSecond/30;
            case 3:return ChronoSecond/60;
            case 4:return ChronoSecond/144;
            default:return ChronoSecond/50;
        }
    }
    string CadenceCase(int hz,int phase,int method,int at,bool hold){
        if(!StartTiming())throw new System.Exception("Invalid arena state");
        int display=0,clock=0,edge=at*720,press=-1,turns=0,count=0;
        bool held=false;
        string result=null;
        while(display<ChronoSecond&&result==null){
            int length=DisplayInterval(hz,turns);
            if(turns++==0&&phase!=0)length=length*37/100;
            display+=length;
            while(result==null){
                int until=method==2?clock+ChronoTick:display;
                if(until>display||until<=clock)break;
                while(edge<until){
                    if(method!=0&&edge>clock){
                        result=StepTiming((edge-clock)/(float)ChronoSecond,held);
                        clock=edge;count++;
                        if(result!=null)break;
                    }
                    held=!held;
                    TimingInput(held);
                    if(held)press=clock;
                    edge=held&&!hold?edge+12*720:int.MaxValue;
                }
                if(result!=null)break;
                result=StepTiming((until-clock)/(float)ChronoSecond,held);
                clock=until;count++;
            }
        }
        if(result==null||clock>display)throw new System.Exception("Missing impact");
        return Invariant($"{hz},{phase},{method},{at},{(hold?1:0)},{press},{clock},{display},{result},{hero.hp},{guard.posture:F3},{hero.posture:F3},{count}");
    }
    public void MeasureCadence(){
        var rows=new List<string>{"hz,phase,method,pressMs,hold,applied,clock,display,result,hp,bossPressure,heroPressure,intervals"};
        try{
            foreach(int hz in new[]{30,50,60,90,120,144,240,0})
            foreach(int phase in new[]{0,37})
            for(int method=0;method<=2;method++)
            foreach(bool hold in new[]{false,true})
            for(int at=640;at<=860;at++)
                rows.Add(CadenceCase(hz,phase,method,at,hold));
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Cadence.csv",rows);
            Debug.Log($"CADENCE PASS {rows.Count-1}");
        }finally{EndTiming();}
    }
}
#endif
