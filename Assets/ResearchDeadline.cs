#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;
public partial class Sanctuary {
    bool deadlineProbe;
    int deadlineTicks;
    public void MeasureDeadline(){
        bool old=trollLeft;
        var lines=new List<string>{"hz,phase,mode,hold,offset,contact,remaining,result"};
        const int open=470*720+7, window=160*720;
        try{
            foreach(int hz in new[]{60,120,240,480})
            for(int phase=0;phase<8;phase++)
            for(int mode=0;mode<3;mode++)
            for(int hold=0;hold<=1;hold++)
            foreach(int offset in new[]{-5760,-2880,-720,-72,-7,-1,0,1,7,72,720,2880,5760}){
                if(!StartTiming())throw new System.Exception("Arena busy");
                trollLeft=false;pulse=0;
                guard.pos=Vector3.forward*1.42f;
                guard.Face(Vector3.back);
                guard.StartMove(Move.Flurry);
                variableProbe=true;deadlineProbe=mode==2;
                int down=open-window+offset,up=hold==1?open+720:down+8640;
                int now=0,step=ChronoSecond/hz;
                while(now<open&&!guard.hit){
                    int end=System.Math.Min(open,now+(now==0&&phase>0?step*phase/8:step));
                    while(now<end&&!guard.hit){
                        int until=end;
                        if(now<down)until=System.Math.Min(until,down);
                        if(now<up)until=System.Math.Min(until,up);
                        if(mode==1&&now==down)until=System.Math.Min(until,now+7);
                        if(mode>0&&now<down+window)until=System.Math.Min(until,down+window);
                        float dt=(until-now)/(float)ChronoSecond;
                        deadlineTicks=now>=down?down+window-until:0;
                        MouseActions(false,false,now==down,now>=down&&now<up,dt);
                        AdvanceDuel(Vector3.zero,guard.pos-hero.pos,dt);
                        now=until;
                    }
                }
                string result=!guard.hit?"miss":hero.hp<MaxHeroLife?"damage":guard.posture>0?"parry":"block";
                lines.Add(Invariant($"{hz},{phase},{mode},{hold},{offset},{(guard.hit?now:-1)},{variableRemaining:R},{result}"));
            }
            File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/Deadline.csv",lines);
            Debug.Log($"DEADLINE PASS {lines.Count-1}");
        }finally{deadlineProbe=variableProbe=false;EndTiming();trollLeft=old;}
    }
}
#endif
