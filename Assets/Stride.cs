using UnityEngine;
using System.Collections.Generic;
public partial class Sanctuary {
    Transform jacket;
    Mesh ribMesh;
    Vector3[] ribs,restRibs;
    void FlexWaist(Fighter f,float tuck){
        // Weight the lower ribs toward the belt so hip rotation travels up the spine.
        Quaternion counter=Quaternion.Slerp(Quaternion.identity,hipsRig.localRotation,.77f);
        for(int i=0;i<ribs.Length;i++){
            Vector3 p=restRibs[i];
            float w=1-Ease((p.y-.94f)/.34f);
            var basePoint=hipsRig.localPosition;
            var following=basePoint+counter*(p-basePoint);
            p=Vector3.Lerp(p,following,w);
            p.z-=.045f*tuck*4*w*(1-w);
            ribs[i]=p;
        }
        FitNeck();
        ribMesh.vertices=ribs;ribMesh.RecalculateNormals();ribMesh.RecalculateBounds();
    }
    readonly List<(Transform part,Vector3[] verts)> supportMesh=new();
    float backGap,lowestRoll;
    void Tailor(Transform t){
        // Width, depth and centre line change independently around the ribs.
        Vector4[] levels={
            new(.88f,.178f,.139f,0),new(.973f,.176f,.136f,0),
            new(1.012f,.178f,.129f,0),new(1.07f,.166f,.128f,.006f),
            new(1.156f,.192f,.146f,.012f),new(1.24f,.222f,.164f,.012f),
            new(1.296f,.244f,.157f,.002f),new(1.343f,.232f,.136f,-.005f),
            new(1.378f,.168f,.11f,0),new(1.401f,.086f,.083f,.013f)
        };
        const int sides=32;
        var verts=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
        for(int j=0;j<levels.Length;j++){
            var l=levels[j];
            for(int i=0;i<=sides;i++){
                float u=i/(float)sides,a=u*2*Mathf.PI;
                float x=Mathf.Sin(a),z=Mathf.Cos(a);
                float shoulder=Ease((l.x-1.17f)/.12f);
                float ridge=shoulder*Mathf.Pow(Mathf.Sin(2*a),2)*.019f;
                float waist=1-Ease((l.x-1)/.22f);
                verts.Add(V(x*l.y,l.x-.035f*shoulder*x*x,l.w+z*(l.z+ridge)-.011f*waist));
                uv.Add(new Vector2(u,l.x));
                int k=verts.Count-1;
                if(i*j!=0)tris.AddRange(new[]{k-sides-2,k-sides-1,k-1,k-sides-1,k,k-1});
            }
        }
        Paint("72412d").SetFloat("_Finish",8);
        jacket=Surface(t,"Gibão",Vector3.zero,"72412d",verts,uv,tris);
        ribMesh=jacket.GetComponent<MeshFilter>().sharedMesh;ribMesh.MarkDynamic();
        restRibs=verts.ToArray();ribs=verts.ToArray();
    }
    void RollSupport(Fighter f){
        if(supportMesh.Count==0){
            foreach(var filter in f.body.GetComponentsInChildren<MeshFilter>(true)){
                var part=filter.transform;
                if(part.IsChildOf(f.arm)||part.IsChildOf(tails))continue;
                Vector3[] data=part==jacket?ribs:part==throat?neckPoints:null;
                for(int i=0;i<2;i++){
                    if(part==arms[i].Part)data=arms[i].Vertices;
                    if(part==legs[i].Part)data=legs[i].Vertices;
                }
                supportMesh.Add((part,data??filter.sharedMesh.vertices));
            }
        }
        float floor=float.MaxValue,back=float.MaxValue;
        foreach(var item in supportMesh){
            var m=item.part.localToWorldMatrix;
            float min=float.MaxValue;
            foreach(var p in item.verts)min=Mathf.Min(min,m.m10*p.x+m.m11*p.y+m.m12*p.z+m.m13);
            floor=Mathf.Min(floor,min);
            if(item.part==jacket)back=min;
        }
        float weight=Ease(f.age/.048f)*(1-Ease((f.age-.45f)/.04f));
        float offset=(.002f-floor)*weight;
        f.body.position+=Vector3.up*offset;
        lowestRoll=floor+offset;
        backGap=back+offset;
    }
    void ShoulderRoll(Fighter f,float tuck,float pitch,float yaw,float stride,float lateral,float height,float transfer){
        float t=f.age;
        float phase=RollDistance(t)/2.88f;
        float heading=Vector3.SignedAngle(f.root.forward,f.rollDir,Vector3.up);
        float tip=Ease(t/.104f)*(1-Ease((t-.195f)/.083f));
        float twist=Ease(t/.16f)*(1-Ease((t-.285f)/.16f));
        // Ease across the shoulder blades before uncoiling the legs.
        float angle=phase*360-15*Mathf.Sin((phase-.75f)*Mathf.PI*4)*Ease((phase-.5f)/.17f)*(1-Ease((phase-.84f)/.16f));
        var rotation=Quaternion.AngleAxis(heading,Vector3.up)*Quaternion.AngleAxis(angle,Vector3.right)
            *Quaternion.Euler(0,6*twist,52*tip);
        float rise=Ease((t-.32f)/.17f);
        var ready=Quaternion.Euler(pitch+28*(1-Ease((t-.413f)/.077f)),yaw,3*stride-7*lateral);
        f.body.localRotation=Quaternion.Slerp(rotation,ready,rise);
        Vector3 hips=V(0,.84f,0);
        Vector3 pivot=V(.052f*tip,.84f+.221f*tuck,.115f*tuck);
        f.body.localPosition=Vector3.Lerp(V(0,.84f-.47f*tuck,0)-rotation*pivot,
            hips-ready*hips+V(.044f*stride+.07f*lateral,height,transfer),rise);
        f.arm.localPosition=Vector3.Lerp(f.arm.localPosition,V(.25f,1.12f,.23f),tuck);
        f.arm.localRotation=Quaternion.Slerp(f.arm.localRotation,Quaternion.Euler(-7,90,0),tuck);
    }
    // Ground phase moves back at the speed of the root. Recovery lifts the heel before driving the knee.
    void SprintFoot(Fighter f,float side,float mix,ref Vector3 anchor,ref Quaternion angle){
        float u=Mathf.Repeat((f.step-Mathf.PI*.5f)/(2*Mathf.PI)+(side<0?.5f:0),1);
        float swing=Mathf.Clamp01((u-.35f)/.65f);
        float heel=Mathf.Sin(Mathf.PI*Ease(swing));
        float lift=Mathf.Sin(Mathf.PI*Mathf.Pow(swing,.72f));
        float z=u<.35f?.275f-1.61f*u:Mathf.Lerp(-.289f,.275f,Ease((swing-.22f)/.69f))-.097f*heel;
        Vector3 dest=V(side*.103f,.25f+.335f*lift,z);
        anchor=Vector3.Lerp(anchor,dest,mix);
        angle=Quaternion.Slerp(angle,Quaternion.Euler(58*lift-15*heel,side*5,0),mix);
    }
}
