using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Cinza.Studies;
using System.Diagnostics;

public static class StudyChecks {
 const string PathName="Docs/TechnicalResearch/ComparativeResults/";
 static readonly List<string> tests=new();
 static void Check(string name,bool passed){
    if(!passed)throw new Exception(name);
    tests.Add(name+",ok");
 }
 static Stock Full(Ability a)=>new Stock{charges=a.spec.capacity};
 static void Cases(Book b){
    var victories=new HashSet<string>();var points=new HashSet<string>();
    var available=new HashSet<string>();
    bool Win(string id)=>victories.Add(id)&&points.Add(id);
    Check("first victory",Win("warden-test"));
    Check("duplicate victory",!Win("warden-test"));
    bool Learn(string victory,string slot){
        if(!points.Contains(victory)||!Array.Exists(b.spells,s=>s.slot==slot&&s.school=="frost")||!available.Add(slot))return false;
        points.Remove(victory);return true;
    }
    Check("wrong school",!Learn("warden-test","E")&&points.Count==1);
    Check("choice",Learn("warden-test","test")&&!Learn("warden-test","Q"));
    Check("no farm",!Win("warden-test")&&points.Count==0);
    var ice=b.Build("Q");var ray=b.Build("E");var area=b.Build("test");
    var q=Full(ice);var e=Full(ray);var slot=Full(area);
    int mana=100;
    Cast c=default;
    Check("wind",c.Start(ice,q,0,0,ref mana)&&!c.Fire(ice,ref q,189)&&c.Fire(ice,ref q,190)&&mana==84);
    Check("shared recovery",!c.Start(ray,e,1,439,ref mana)&&c.Start(ray,e,1,440,ref mana)&&c.Fire(ray,ref e,760));
    q.Recover(ice,2589);Check("before cooldown",q.charges==0);
    q.Recover(ice,2590);Check("cooldown",q.charges==1);
    slot.Consume(area,0);slot.Consume(area,500);slot.Recover(area,2999);
    Check("empty",slot.charges==0);slot.Recover(area,3000);Check("one",slot.charges==1);
    slot.Recover(area,6000);Check("two",slot.charges==2&&slot.next==0);
    var target=new Target{hp=200};
    target.Apply(ice,450,1);target.Apply(b.Build("E","cold-edge"),760,1);
    Check("synergy",target.hp==141&&target.pressure==23&&target.coldUntil==2250);
    target.Apply(b.Build("E","cold-edge"),2250,1);
    Check("expires",target.hp==109);
    Check("deduplicate",b.Build("Q","focus","focus").period==1920&&ice.period==2400);
    target=new Target{hp=200};
    target.Apply(area,0,1);target.Apply(area,250,1);target.Apply(area,400,1);
    target.Advance(499);Check("stack cap",target.stacks==2&&target.hp==176);
    target.Advance(1900);Check("period",target.hp==158&&target.stacks==0);
    target.Apply(area,2000,1);target.Apply(area,2050,2);
    Check("source replaces",target.owner==2&&target.stacks==1&&target.nextDot==2550);
    foreach(int hz in new[]{30,60,120,144}){
        var bolt=new Bolt{live=true,launched=190};
        int hits=0;
        for(int n=0;n<hz*2;n++)if(bolt.Hit(ice,n*1000/hz,9,.74f))hits++;
        Check("sweep "+hz,hits==1);
    }
    var offsets=new[]{Vector2.zero,new Vector2(3.5f,0),new Vector2(3.501f,0),new Vector2(2,2),new Vector2(0,-4)};
    var victims=new Target[offsets.Length];
    for(int j=0;j<victims.Length;j++)victims[j].hp=100;
    int ApplyArea(int time){
        int hits=0;
        for(int j=0;j<victims.Length;j++)if(Aimed(area,offsets[j].x,offsets[j].y)){
            victims[j].Apply(area,time,5);hits++;
        }
        return hits;
    }
    c=default;mana=100;slot=Full(area);
    Check("area start",c.Start(area,slot,2,0,ref mana)&&c.Fire(area,ref slot,150)&&ApplyArea(150)==3);
    Check("area follow",c.Start(area,slot,2,390,ref mana)&&c.Fire(area,ref slot,540)&&ApplyArea(540)==3);
    Check("area exhausted",!c.Start(area,slot,2,780,ref mana)&&mana==76);
    for(int j=0;j<victims.Length;j++)victims[j].Advance(2040);
    Check("area boundary",victims[1].hp==66&&victims[2].hp==100);
    Check("area effects",victims[0].pressure==10&&victims[3].coldUntil==1740&&victims[4].pressure==0);
    var end=new Bolt{live=true};
    Check("bolt cap",!end.Hit(ice,1500,18.3f,0)&&!end.live);
    Check("area",Aimed(area,2,2)&&!Aimed(area,3,3));
    Check("line",Aimed(ray,16,.79f)&&!Aimed(ray,16,.8f)&&!Aimed(ray,-1,0)&&!Aimed(ray,16.01f,0));
    mana=15;c=default;Check("cost",!c.Start(ice,q,0,0,ref mana)&&mana==15);
 }
 static bool Aimed(in Ability a,float z,float x){
    var s=a.spec;
    return s.aim=="line"?z>=0&&z<=s.range&&Math.Abs(x)<s.radius:x*x+z*z<=s.radius*s.radius;
 }
 sealed class Unit {
    public Stock q,e;
    public Cast cast;
    public Target target;
    public Bolt bolt;
    public int stamina;
 }
 sealed class World {
    readonly Ability[] skills;
    readonly Unit[] units;
    readonly Stock[] q,e;
    readonly Cast[] cast;
    readonly Target[] targets;
    readonly Bolt[] bolts;
    readonly int[] stamina;
    readonly int n;
    public World(Book b,int count){
        n=count;skills=new[]{b.Build("Q","focus"),b.Build("E","cold-edge")};
        units=new Unit[n];q=new Stock[n];e=new Stock[n];cast=new Cast[n];
        targets=new Target[n];bolts=new Bolt[n];stamina=new int[n];
        for(int i=0;i<n;i++)units[i]=new Unit();
    }
    public void Reset(){
        for(int i=0;i<n;i++){
            var u=units[i];u.q=q[i]=Full(skills[0]);u.e=e[i]=Full(skills[1]);
            u.cast=cast[i]=default;u.bolt=bolts[i]=default;u.stamina=stamina[i]=100;
            u.target=targets[i]=new Target{hp=50000};
        }
    }
    void Input(int i,int t,ref Stock ice,ref Stock ray,ref Cast c,ref int energy){
        ice.Recover(skills[0],t);ray.Recover(skills[1],t);
        energy=Math.Min(100,energy+1);
        if((t/10+i)%23!=0)return;
        int index=(t/230+i)%2;
        c.Start(skills[index],index==0?ice:ray,index,t,ref energy);
    }
    void Emit(int i,int t,ref Stock ice,ref Stock ray,ref Cast c,ref Bolt bolt,ref Target target){
        if(!c.waiting)return;
        if(c.slot==0){
            if(c.Fire(skills[0],ref ice,t))bolt=new Bolt{live=true,source=i,launched=t};
        }else if(c.Fire(skills[1],ref ray,t)&&Aimed(skills[1],5+i%13,(i%6)*.17f))target.Apply(skills[1],t,i);
    }
    void Resolve(int i,int t,ref Bolt bolt,ref Target target){
        if(bolt.live&&bolt.Hit(skills[0],t,5+i%13,(i%6)*.17f))target.Apply(skills[0],t,bolt.source);
        target.Advance(t);
    }
    public void Run(bool split,int ticks){
        for(int t=0;t<ticks*10;t+=10){
            if(split){
                for(int i=0;i<n;i++)Input(i,t,ref q[i],ref e[i],ref cast[i],ref stamina[i]);
                for(int i=0;i<n;i++)Emit(i,t,ref q[i],ref e[i],ref cast[i],ref bolts[i],ref targets[i]);
                for(int i=0;i<n;i++)Resolve(i,t,ref bolts[i],ref targets[i]);
            }else for(int i=0;i<n;i++){
                var u=units[i];
                Input(i,t,ref u.q,ref u.e,ref u.cast,ref u.stamina);
                Emit(i,t,ref u.q,ref u.e,ref u.cast,ref u.bolt,ref u.target);
                Resolve(i,t,ref u.bolt,ref u.target);
            }
        }
    }
    public long Compare(){
        long sum=0;
        for(int i=0;i<n;i++){
            var u=units[i];
            if(!u.q.Equals(q[i])||!u.e.Equals(e[i])||!u.cast.Equals(cast[i])||!u.target.Equals(targets[i])||
                !u.bolt.Equals(bolts[i])||u.stamina!=stamina[i])throw new Exception("Divergence "+i);
            sum+=50000-targets[i].hp;
        }
        return sum;
    }
 }
 public static void Run(){
    var json=File.ReadAllText("Assets/Editor/AbilityLab/Study.json");
    var book=Book.Read(json);
    Cases(book);
    foreach(var invalid in new[]{json.Replace("2400","0"),json.Replace("pressure","unknown"),json.Replace("pulse-study","ray")}){
        bool rejected=false;try{Book.Read(invalid);}catch(FormatException){rejected=true;}
        Check("invalid "+tests.Count,rejected);
    }
    var report=new List<string>{"count,ticks,iteration,split,ms,allocated,damage"};
    foreach(int count in new[]{2,16,128,1024}){
        int ticks=count<100?12000:1500;
        var world=new World(book,count);
        var timer=new Stopwatch();
        for(int trial=-2;trial<12;trial++){
            world.Reset();
            double[] ms=new double[2];long[] bytes=new long[2];
            for(int pass=0;pass<2;pass++){
                int split=(trial+pass)&1;
                long before=GC.GetAllocatedBytesForCurrentThread();
                timer.Restart();world.Run(split==1,ticks);timer.Stop();
                bytes[split]=GC.GetAllocatedBytesForCurrentThread()-before;
                ms[split]=timer.Elapsed.TotalMilliseconds;
            }
            long damage=world.Compare();
            if(damage<=0)throw new Exception("No hits");
            if(trial>=0)for(int k=0;k<2;k++)report.Add(FormattableString.Invariant($"{count},{ticks},{trial},{k},{ms[k]:F6},{bytes[k]},{damage}"));
        }
    }
    File.WriteAllLines(PathName+"AbilityChecks.csv",tests);
    File.WriteAllLines(PathName+"AbilityCost.csv",report);
    UnityEngine.Debug.Log("ABILITY PASS "+tests.Count);
 }
}

