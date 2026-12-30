using UnityEngine;
using System.Collections.Generic;
public partial class Sanctuary {
    readonly List<Renderer> pixelFx=new(),studyFx=new();
    readonly Material[] glows=new Material[4];
    Transform Halo(Transform parent,Vector3 p,float size,int mode){
        if(!glows[mode]){
            glows[mode]=new Material(Resources.Load<Shader>("Embers"));
            glows[mode].SetFloat("_Mode",mode);
        }
        var g=GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(g.GetComponent<Collider>());
        var t=g.transform;
        t.SetParent(parent,false);t.localPosition=p;t.localScale=Vector3.one*size;
        var r=g.GetComponent<Renderer>();
        r.sharedMaterial=glows[mode];
        r.localBounds=new Bounds(Vector3.zero,Vector3.one*3);
        r.enabled=natural;
        studyFx.Add(r);return t;
    }
    void InitAtmosphere(){
        for(int i=0;i<fires.Count;i++){
            var t=fires[i];
            pixelFx.Add(t.GetComponent<Renderer>());
            if(i%7==0)Halo(terrain,t.localPosition+V(0,.25f,0),1.31f,0);
        }
        foreach(var parent in new[]{beam,dart,frost,chargeOrb})pixelFx.AddRange(parent.GetComponentsInChildren<Renderer>(true));
        Halo(chargeOrb,Vector3.zero,3.6f,1);
        Halo(beam,Vector3.zero,1,2);
        var trail=Halo(dart,Vector3.zero,1.6f,3);
        trail.localRotation=Quaternion.Euler(0,180,0);
        for(int i=0;i<13;i++){
            bool main=i==0;
            var p=Dir(i*137)*.067f;
            var shard=Forge(dart,main?Vector3.zero:V(p.x,p.z,-.196f),.098f,.115f,"+9edbff",-.37f,0,-.175f,.98f,.09f,.69f,.58f,0);
            if(!main)shard.localScale=V(.25f,.65f,.33f);
            shard.localRotation=Quaternion.Euler(90+i%4*4,i*137,0);
            studyFx.Add(shard.GetComponent<Renderer>());
        }
        for(int i=0;i<14;i++){
            var shard=Forge(frost,Dir(i*25.72f)*.4f,.066f,.054f,"+90d5ef",0,.99f,.087f,.92f,.235f+i%5*.058f,0);
            shard.localRotation=Quaternion.Euler(18,i*25.72f,7);
            studyFx.Add(shard.GetComponent<Renderer>());
        }
    }
    void SetAtmosphere(){
        foreach(var r in pixelFx)r.enabled=!natural;
        foreach(var r in studyFx)r.enabled=natural;
    }
    void StudyLight(){
        bool flash=beamLife>0,cast=chargeOrb.gameObject.activeSelf;
        Vector3 source=flash?beam.position:flight>0?dart.position:cast?chargeOrb.position:guard.pos;
        Shader.SetGlobalVector("_ArcOrigin",source);
        Shader.SetGlobalVector("_ArcEnd",flash?beam.TransformPoint(Vector3.forward):source);
        bool cold=flight>0||cast&&hero.move==Move.Ice;
        var c=cold?V(.073f,.64f,1.62f):V(2.23f,.025f,.052f);
        Shader.SetGlobalVector("_ArcColor",new Vector4(c.x,c.y,c.z,onTrail?0:flash?beamLife*2:cast?.28f:flight>0?.46f:0));
    }
}
