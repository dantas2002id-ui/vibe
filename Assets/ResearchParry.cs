#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;
public partial class Sanctuary {
    public void MeasureParry(){
        checking=true;common=false;
        foreach(bool chronological in new[]{false,true}){
        var rows=new List<string>{"hz,phase,prior,held,lead,issued,contact,feedback,damage,playerPosture,bossPosture,penalty,window"};
        foreach(int hz in new[]{30,60,90,120,144,240})
        for(int phase=0;phase<4;phase++)
        foreach(int prior in new[]{0,1,2,3,4})
        foreach(bool held in new[]{false,true})
        for(int lead=-50;lead<=240;lead+=5){
            ResetFight();ResetDefense();
            hero.pos=Vector3.zero;guard.pos=Vector3.forward*1.45f;
            hero.Face(Vector3.forward);guard.Face(Vector3.back);
            hero.StartMove(Move.Idle);guard.StartMove(Move.Heavy);
            hero.velocity=hero.knock=hero.momentum=Vector3.zero;
            guard.velocity=guard.knock=guard.momentum=Vector3.zero;
            delay=99;freeze=0;pending=Move.Idle;stamina=100;
            int hp=hero.hp;
            float at=-1,contact=-1,window=-1;
            int penalty=-1;
            int taps=0;
            for(int i=0;i<hz;i++){
                float ms=(4*i+phase+1)*250f/hz;
                float dt=i==0?(phase+1)*.25f/hz:1f/hz;
                // Prior 120 ms taps. The fourth condition includes a reset gap.
                int scheduled=820-lead-(prior==4?(taps==0?540:0):(prior-taps)*120);
                int count=prior==4?1:prior;
                bool tap=taps<=count && ms>=scheduled;
                if(chronological && tap){
                    float before=Mathf.Clamp(dt-(ms-scheduled)*.001f,0,dt);
                    if(before>0){
                        MouseActions(false,false,false,held&&at>=0,before);
                        AdvanceDuel(Vector3.zero,Vector3.forward,before);
                        if(guard.hit){contact=ms;break;}
                    }
                    dt-=before;
                }
                if(tap && taps==count){
                    at=chronological?scheduled:ms;
                    penalty=parryLock>Mathf.Min(dt,1f/120)?Mathf.Min(3,mistimed+1):0;
                    window=ParryWindow*Mathf.Pow(.6f,penalty);
                }
                if(tap)taps++;
                MouseActions(false,false,tap,tap||held&&at>=0,dt);
                AdvanceDuel(Vector3.zero,Vector3.forward,dt);
                if(guard.hit){contact=ms;break;}
            }
            if(contact<0)throw new System.Exception(Invariant($"No contact {hz} {phase} {prior} {held} {lead}"));
            string result=hero.hp<hp?"damage":guard.posture>0?"parry":"block";
            rows.Add(Invariant($"{hz},{phase},{prior},{held},{lead},{at:F5},{contact:F5},{result},{hp-hero.hp},{hero.posture:F3},{guard.posture:F3},{penalty},{window:F5}"));
        }
        File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/"+(chronological?"ParryOrdered":"ParryTiming")+".csv",rows);
        Debug.Log($"PARRY PASS {rows.Count-1} {chronological}");
        }
    }
}
#endif
