using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cinza.Studies {
[Serializable] public sealed class Effect {
    public string op;
    public int value,duration,interval,maxStacks;
}
[Serializable] public sealed class Spell {
    public string id,school,slot,aim;
    public int cost,cast,recover,cooldown,capacity,speed,lifetime,range;
    public float radius;
    public Effect[] effects;
}
[Serializable] public sealed class Mod {
    public string id,source,slot,op;
    public int value;
}
[Serializable] public sealed class Book {
    public Spell[] spells;
    public Mod[] modifiers;
    public static Book Read(string json){
        var book=JsonUtility.FromJson<Book>(json);
        var ids=new HashSet<string>();var slots=new HashSet<string>();
        foreach(var s in book.spells){
            if(string.IsNullOrEmpty(s.id)||!ids.Add(s.id)||!slots.Add(s.slot)||s.cost<0||s.cast<0||s.recover<0||
               s.cooldown<=0||s.capacity<1||s.radius<=0||s.effects==null||s.effects.Length==0)throw new FormatException("Spell "+s.id);
            if(s.aim switch {"bolt"=>s.lifetime<=0||s.speed<=0,"line"=>s.range<=0,"area"=>false,_=>true})throw new FormatException("Aim "+s.id);
            foreach(var e in s.effects){
                if(e.op switch {"damage" or "pressure"=>e.value<0,"chill"=>e.duration<=0,
                    "dot"=>e.interval<=0||e.duration<e.interval||e.maxStacks<1||e.value<=0,_=>true})
                    throw new FormatException("Effect "+e.op);
            }
        }
        foreach(var m in book.modifiers)
            if(!ids.Add(m.id)||!slots.Contains(m.slot)||m.value<0||m.op is not ("rate" or "shatter"))throw new FormatException("Mod "+m.id);
        return book;
    }
    public Ability Build(string slot,params string[] equipped){
        var s=Array.Find(spells,x=>x.slot==slot)??throw new ArgumentException(slot);
        int rate=0,shatter=0;
        var unique=new HashSet<string>();
        foreach(string id in equipped){
            if(!unique.Add(id))continue;
            var m=Array.Find(modifiers,x=>x.id==id)??throw new ArgumentException(id);
            if(m.slot!=slot)continue;
            if(m.op=="rate")rate+=m.value;else shatter+=m.value;
        }
        return new Ability(s,rate,shatter);
    }
}
public readonly struct Ability {
    public readonly Spell spec;
    public readonly int period,bonus;
    public Ability(Spell s,int rate,int bonus){
        spec=s;period=(int)Math.Ceiling(100.0*s.cooldown/(100+rate));this.bonus=bonus;
    }
}
public struct Stock {
    public int charges,next;
    public void Recover(in Ability a,int now){
        while(charges<a.spec.capacity && next>0 && now>=next){
            charges++;next=charges==a.spec.capacity?0:next+a.period;
        }
    }
    public void Consume(in Ability a,int now){
        if(charges<=0)throw new InvalidOperationException("No charges");
        if(charges==a.spec.capacity)next=now+a.period;
        charges--;
    }
}
public struct Target {
    public int hp,pressure,coldUntil,dotUntil,stacks,nextDot,interval,tickDamage,owner;
    public void Advance(int time){
        while(stacks>0&&nextDot<=time&&nextDot<=dotUntil){
            hp=Math.Max(0,hp-stacks*tickDamage);nextDot+=interval;
        }
        if(time>=dotUntil)stacks=0;
    }
    public void Apply(in Ability ability,int time,int source){
        Advance(time);
        foreach(var e in ability.spec.effects){
            switch(e.op){
                case "damage":hp=Math.Max(0,hp-e.value-(coldUntil>time?ability.bonus:0));break;
                case "pressure":pressure+=e.value;break;
                case "chill":coldUntil=Math.Max(coldUntil,time+e.duration);break;
                case "dot":
                    if(stacks==0||owner!=source){owner=source;nextDot=time+e.interval;stacks=0;}
                    stacks=Math.Min(stacks+1,e.maxStacks);interval=e.interval;tickDamage=e.value;dotUntil=time+e.duration;
                    break;
            }
        }
    }
}
public struct Cast {
    public int release,freeAt,slot;
    public bool waiting;
    public bool Start(in Ability a,in Stock stock,int index,int now,ref int stamina){
        if(waiting||now<freeAt||stock.charges==0||stamina<a.spec.cost)return false;
        stamina-=a.spec.cost;release=now+a.spec.cast;freeAt=release+a.spec.recover;
        slot=index;waiting=true;return true;
    }
    public bool Fire(in Ability a,ref Stock stock,int now){
        if(!waiting||now<release)return false;
        stock.Consume(a,release);waiting=false;return true;
    }
}
public struct Bolt {
    public int launched,source;
    public bool live;
    public float last;
    public bool Hit(in Ability a,int now,float z,float x){
        if(!live||now<launched)return false;
        int elapsed=now-launched;
        float end=Math.Min(a.spec.lifetime,elapsed)*a.spec.speed*.001f;
        float gap=z-Mathf.Clamp(z,last,end);
        bool hit=gap*gap+x*x<a.spec.radius*a.spec.radius;
        last=end;
        if(hit||elapsed>=a.spec.lifetime)live=false;
        return hit;
    }
}
}
