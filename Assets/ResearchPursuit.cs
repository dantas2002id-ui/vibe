#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;
public partial class Sanctuary {
    // Isolate Approach from the attack, recovery and human input.
    public void MeasurePursuit(bool holdout=false,bool boundary=false){
        var events=new List<string>{"policy,hz,path,pressure,prior,seed,step,time,stop,pace,old,remaining,gap,limit,plan,attack,reason"};
        checking=true;
        common=false;
        var saved=tactics;
        var rows=new List<string>{"hz,range,path,pressure,prior,seed,first,commit,replans,elapsed,atRange,walked,closing"};
        try{
            foreach(int policy in holdout?new[]{0,7}:new[]{0,1,2,3,4,5,6,7}){
            rows.RemoveRange(1,rows.Count-1);
            foreach(int hz in boundary?new[]{120,240,480,960}:holdout?new[]{120,240}:new[]{60,120})foreach(float origin in holdout?new[]{6f}:new[]{2.2f,4.6f,7.2f})
            foreach(string path in new[]{"still","retreat","close","cross"})
            foreach(string pressure in new[]{"neutral","press","risk","both","mage"})
            foreach(Move prior in new[]{Move.Idle,Move.Rush})
            for(int seed=0;seed<128;seed++){
                if(boundary&&((seed!=26&&seed!=49&&seed!=87&&seed!=102)||(path!="retreat"&&path!="cross")))continue;
                var scenario=new System.Random(1337+seed*61);
                float range=holdout?4.1f+4f*(float)scenario.NextDouble():origin;
                float until=holdout?.45f+.8f*(float)scenario.NextDouble():.85f;
                float pace=holdout?.8f+.4f*(float)scenario.NextDouble():1f;
                ResetFight();ResetDefense();chill=0;
                System.Array.Clear(memory,0,memory.Length);
                if(pressure=="mage")for(int i=0;i<3;i++)RememberSpell();
                hero.posture=pressure=="press"||pressure=="both"?85:20;
                guard.posture=pressure=="risk"||pressure=="both"?85:20;
                hero.StartMove(Move.Idle);guard.StartMove(Move.Idle);
                guard.pos=Vector3.back*(range*.5f);
                hero.pos=Vector3.forward*(range*.5f);
                hero.Face(Vector3.back);guard.Face(Vector3.forward);
                guard.velocity=guard.momentum=guard.knock=Vector3.zero;
                hero.velocity=Vector3.zero;
                plannedStrike=Move.Idle;lastStrike=prior;planLife=0;
                tactics=new System.Random(7919*seed+(holdout?3719:153));
                float dt=1f/hz,distance=range,walked=0,time=0;
                int plans=0;
                float decisionRange=range;
                bool extended=false;
                Move first=Move.Idle;
                for(int step=0;step<3*hz;step++){
                    time=(step+1)*dt;
                    Vector3 v=path=="retreat"?Vector3.forward*2.7f:
                        path=="close"?Vector3.back*2.4f:path=="cross"?Vector3.right*3.2f:Vector3.zero;
                    if(step>0)Walk(hero,time<=until?v*pace:Vector3.zero,dt);
                    var diff=hero.pos-guard.pos;
                    distance=diff.magnitude;
                    Turn(guard,diff,dt);
                    var pos=guard.pos;
                    if(policy>0 && !extended && plannedStrike!=Move.Idle && planLife<=dt && decisionRange-distance>.45f){
                        float reach=plannedStrike==Move.Rush?5.68f:plannedStrike==Move.Thrust?3.65f:plannedStrike==Move.Flurry?2.08f:2.35f;
                        float eta=Mathf.Max(0,distance-reach)/PursuitSpeed;
                        if(policy>=4){
                            float budget=policy==4?.8f:policy==5?1.5f:policy==6?.75f:.8f;
                            if(plannedStrike!=Move.Rush && eta<=budget && (policy!=7||plans==1)){
                                planLife=eta+.08f;
                                extended=true;
                            }
                        }else if(policy!=3 || eta<=.4f){
                            planLife=policy==1?.29f:policy==2?.58f:.425f;
                            extended=true;
                        }
                    }
                    bool decide=plannedStrike==Move.Idle||planLife<=dt||distance<=2.35f&&plannedStrike==Move.Rush;
                    var old=plannedStrike;
                    float left=planLife;
                    Approach(diff,dt);
                    if(boundary&&(decide||guard.attacking||step+1==3*hz)){
                        var reason=old==Move.Idle?"initial":left<=dt?"expired":decide?"near":guard.attacking?"reach":"end";
                        float limit=old==Move.Idle?0:old==Move.Rush?5.68f:old==Move.Thrust?3.65f:old==Move.Flurry?2.08f:2.35f;
                        var after=guard.attacking?lastStrike:plannedStrike;
                        events.Add(Invariant($"{policy},{hz},{path},{pressure},{prior},{seed},{step},{time:R},{until:R},{pace:R},{old},{left:R},{distance:R},{limit:R},{after},{(guard.attacking?1:0)},{reason}"));
                    }
                    if(decide){plans++;decisionRange=distance;extended=false;}
                    if(step==0)first=guard.attacking?lastStrike:plannedStrike;
                    walked+=Vector3.Distance(pos,guard.pos);
                    if(guard.attacking)break;
                }
                var commit=guard.attacking?lastStrike:Move.Idle;
                string start=range.ToString(holdout?"F5":"F1",System.Globalization.CultureInfo.InvariantCulture);
                rows.Add(Invariant($"{hz},{start},{path},{pressure},{prior},{seed},{first},{commit},{plans-1},{time:F5},{distance:F4},{walked:F4},{PursuitSpeed:F2}"));
            }
            if(!boundary)File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/"+(holdout?"Holdout":"Pursuit")+(policy==0?"":policy.ToString())+".csv",rows);
            }
            if(boundary){
                File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Boundary.csv",events);
                Debug.Log($"BOUNDARY PASS 2 x {rows.Count-1}");
            }else Debug.Log(holdout?$"HOLDOUT PASS 2 x {rows.Count-1}":$"PURSUIT PASS 8 x {rows.Count-1}");
        }finally{tactics=saved;checking=false;}
    }
}
#endif
