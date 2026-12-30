#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;

public partial class Sanctuary {
    bool variableWalk,variableProbe;
    Vector3 variableContact;
    float variableRemaining;
    void VariableStep(Vector3 goal,float dt){
        var v=hero.velocity;
        var delta=goal-v;
        float dot=Vector3.Dot(goal,v);
        // Split exactly where the projected velocity stops opposing the desired motion.
        if(goal!=Vector3.zero&&dot<0){
            float stop=Mathf.Min(dt,delta.magnitude*(-dot)/(73*Vector3.Dot(goal,delta)));
            var mid=Vector3.MoveTowards(v,goal,73*stop);
            hero.pos+=(v+mid)*(.5f*stop);
            dt-=stop;v=mid;
        }
        float acceleration=goal==Vector3.zero?54:43;
        float ramp=Mathf.Min(dt,(goal-v).magnitude/acceleration);
        hero.velocity=Vector3.MoveTowards(v,goal,acceleration*dt);
        hero.pos+=(v+hero.velocity)*(.5f*ramp)+hero.velocity*(dt-ramp);
        hero.step+=hero.velocity.magnitude*dt*3.9f;
    }
    public void MeasureVariable(){
        bool old=trollLeft;
        var lines=new List<string>{"seed,path,mode,hz,phase,range,angle,speed,change,down,up,contact,result,hp,x,z,calls,remaining"};
        try{
            for(int seed=0;seed<96;seed++){
                var rng=new System.Random(60103+109*seed);
                float distance=1.24f+1.22f*(float)rng.NextDouble();
                float angle=-22+44*(float)rng.NextDouble();
                float speed=.2f+.32f*(float)rng.NextDouble();
                int change=rng.Next(265,481),release=rng.Next(430,571);
                foreach(string path in new[]{"brake","reverse","corner","release","tap"})
                foreach(int mode in new[]{0,1,2,3,4,5,6}){
                    int hz=mode==5?4000:mode==4?2000:120;
                    for(int phase=0;phase<(hz==120?8:1);phase+=2){
                        if(!StartTiming())throw new System.Exception("Arena busy");
                        trollLeft=false;pulse=0;
                        guard.pos=Vector3.forward*distance;
                        guard.Face(Quaternion.Euler(0,angle,0)*Vector3.back);
                        guard.StartMove(Move.Flurry);
                        variableWalk=mode>=2;variableProbe=true;variableRemaining=0;
                        int down=path=="release"?210:path=="tap"?rngTap(seed):999;
                        int up=path=="release"?release:path=="tap"?down+12:999;
                        var dir=(seed%2==0?Vector3.left:Vector3.right)*speed;
                        var after=path=="brake"?Vector3.zero:path=="corner"?Vector3.forward*speed:-dir;
                        int now=0,step=ChronoSecond/hz,calls=0;
                        const int open=470*720+7,last=574*720-7;
                        while(now<last&&!guard.hit){
                            int end=System.Math.Min(last,now+(now==0&&phase>0?step*phase/8:step));
                            while(now<end&&!guard.hit){
                                int until=end;
                                if(now<open)until=System.Math.Min(until,open);
                                if(now<change*720)until=System.Math.Min(until,change*720);
                                if(now<down*720)until=System.Math.Min(until,down*720);
                                if(now<up*720)until=System.Math.Min(until,up*720);
                                if(mode==6&&now==down*720)until=System.Math.Min(until,now+7);
                                if(mode==6&&now<(down+160)*720)until=System.Math.Min(until,(down+160)*720);
                                if(mode==1||(mode==3||mode==6)&&now>=open)until=System.Math.Min(until,now+ChronoSecond/480);
                                float dt=(until-now)/(float)ChronoSecond;
                                MouseActions(false,false,now==down*720,now>=down*720&&now<up*720,dt);
                                AdvanceDuel(now<change*720?dir:after,guard.pos-hero.pos,dt);
                                now=until;calls++;
                            }
                        }
                        string outcome=!guard.hit?"miss":hero.hp<MaxHeroLife?"damage":guard.posture>0?"parry":"block";
                        var sample=guard.hit?variableContact:hero.pos;
                        lines.Add(Invariant($"{seed},{path},{mode},{hz},{phase},{distance:R},{angle:R},{speed:R},{change},{down},{up},{(guard.hit?now:-1)},{outcome},{hero.hp},{sample.x:R},{sample.z:R},{calls},{variableRemaining:R}"));
                    }
                }
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Variable.csv",lines);
            Debug.Log($"VARIABLE PASS {lines.Count-1}");
        }finally{variableProbe=variableWalk=false;EndTiming();trollLeft=old;}
    }
    static int rngTap(int seed)=>286+(seed*73)%214;
}
#endif
