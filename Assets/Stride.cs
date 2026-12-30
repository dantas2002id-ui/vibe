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
                if(!part.gameObject.activeInHierarchy||!filter.GetComponent<Renderer>().enabled)continue;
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
    // Boot sole extends from the heel at -0.114 to the toe at 0.204.
    static void RollSole(ref Vector3 center,ref Quaternion rotation,float pitch){
        Vector3 pivot=V(0,-.245f,pitch>=0?.204f:-.114f);
        Quaternion next=rotation*Quaternion.Euler(pitch,0,0);
        center+=rotation*pivot-next*pivot;
        rotation=next;
    }
    void ArmorStep(Fighter f,float side,Vector3 along,float speed,float sprint,ref Vector3 center,ref Quaternion rotation){
        float u=Mathf.Repeat(f.step/(2*Mathf.PI)-.25f+(side<0?.5f:0),1);
        float stance=Mathf.Lerp(.54f,.36f,sprint);
        float swing=Mathf.Clamp01((u-stance)/(1-stance));
        float weight=Ease(speed/.72f);
        // During support the horizontal translation cancels the distance travelled by Walk.
        float length=2*Mathf.PI/(3.9f*f.root.localScale.x);
        float offset=u<stance?stance*.5f-u:stance*(Ease(swing)-.5f);
        float lift=Mathf.Sin(swing*Mathf.PI);
        float toe=Ease((u-stance+.115f)/.16f)*(1-Ease((swing-.17f)/.52f));
        float heel=1-Ease(u/.102f)+Ease((swing-.73f)/.27f);
        var track=along;
        track.x*=.58f;
        Vector3 step=V(side*(.131f+.024f*lift),.249f+lift*(.063f+.088f*sprint),0)
                    +track*(offset*length-.059f*lift*toe);
        var turn=Quaternion.Euler(0,side*(6+4*lift),0);
        RollSole(ref step,ref turn,((24+12*sprint)*toe-11*heel)*along.z);
        center=Vector3.Lerp(center,step,weight);
        rotation=Quaternion.Slerp(rotation,turn,weight);
    }
    // Push from the trailing foot, transfer weight and plant before the overhead blow.
    void PunishFoot(Fighter f,float side,ref Vector3 center,ref Quaternion rotation){
        bool lead=side<0;
        float age=f.age;
        float distance=f.stepTravel/f.root.localScale.x;
        float travelled=Vector3.Dot(f.pos-f.stepOrigin,f.root.forward)/f.root.localScale.x;
        float power=Ease(f.stepTravel/1.22f);
        float start=lead?.041f:Mathf.Lerp(.325f,.174f,power);
        float stop=lead?Mathf.Lerp(.292f,.364f,power):.538f;
        float step=Ease((age-start)/(stop-start));
        float lift=Mathf.Sin(step*Mathf.PI);
        float recover=Ease((age-(lead?1.275f:1.01f))/.274f);
        float resetLift=Mathf.Sin(recover*Mathf.PI);
        Vector3 origin=f.priorFeet[lead?0:1];
        Vector3 plant=V(side*.213f,.249f,lead?.256f:-.198f);
        Vector3 end=V(side*.149f,.249f,-side*.065f);
        // In travel space each support point is fixed while the root passes over it.
        float landing=Mathf.Min(distance,travelled+Mathf.Max(0,distance-distance*Ease((age-.09f)/.34f)));
        Vector3 ankle=Vector3.Lerp(origin,plant+Vector3.forward*landing,step)-Vector3.forward*travelled;
        if(age>=.43f)ankle=Vector3.Lerp(origin-Vector3.forward*travelled,plant,step);
        center=Vector3.Lerp(ankle,end,recover);
        center.y=.249f+lift*(.085f+power*(lead?.204f:.12f))+.076f*resetLift;
        rotation=Quaternion.Euler(0,side*10,0);
        float toe=lead?15*lift-12*Ease((age-.275f)/.067f)*(1-Ease((age-.364f)/.063f)):
            34*Ease((age-.084f)/.11f)*(1-Ease((age-.278f)/.233f));
        RollSole(ref center,ref rotation,toe*power);
    }
    void RushFoot(Fighter f,float side,ref Vector3 center,ref Quaternion rotation){
        float t=f.age;
        float scale=f.root.localScale.x;
        bool lead=side<0;
        float weight=Ease(t/.22f)*(1-Ease((t-.92f)/.66f));
        float flight=Mathf.Clamp01((t-.37f)/.28f);
        float drive=Ease((t-.27f)/.115f);
        float land=Ease((t-.65f)/.09f);
        float z,lift,pitch;
        if(lead){
            float reach=Ease((t-.36f)/.29f);
            // Track actual displacement so the planted heel stays put when the target blocks travel.
            float brake=t>=.65f?Vector3.Dot(f.pos-f.rushLanding,f.root.forward)/scale:0;
            z=Mathf.Lerp(.13f,.50f,reach)-brake;
            lift=.225f*Mathf.Sin(Mathf.PI*Ease((t-.265f)/.385f));
            pitch=18*drive-30*reach+12*land;
        }else{
            float thrust=RushDistance(Mathf.Min(t,.37f))/scale;
            float follow=Ease((t-.55f)/.35f);
            z=-.17f-thrust+.25f*follow;
            lift=.135f*Mathf.Sin(Mathf.PI*flight)+.055f*Ease(flight)*(1-follow);
            pitch=43*drive-43*follow;
        }
        Vector3 target=V(side*.158f,.249f+lift,z);
        var turn=Quaternion.Euler(0,side*(lead?5:13),0);
        RollSole(ref target,ref turn,pitch);
        center=Vector3.Lerp(center,target,weight);
        rotation=Quaternion.Slerp(rotation,turn,weight);
    }
    // Ground phase moves back at the speed of the root. Recovery lifts the heel before driving the knee.
    void SprintFoot(Fighter f,float side,float mix,ref Vector3 anchor,ref Quaternion angle){
        float u=Mathf.Repeat((f.step-Mathf.PI*.5f)/(2*Mathf.PI)+(side<0?.5f:0),1);
        float swing=Mathf.Clamp01((u-.35f)/.65f);
        float heel=Mathf.Sin(Mathf.PI*Ease(swing));
        float lift=Mathf.Sin(Mathf.PI*Mathf.Pow(swing,.72f));
        float z=u<.35f?.275f-1.61f*u:Mathf.Lerp(-.289f,.275f,Ease((swing-.22f)/.69f))-.097f*heel;
        bool heavy=f==guard;
        Vector3 dest=V(side*(heavy?.127f:.103f),.25f+(heavy?.25f:.335f)*lift,z/f.root.localScale.x);
        anchor=Vector3.Lerp(anchor,dest,mix);
        angle=Quaternion.Slerp(angle,Quaternion.Euler(58*lift-15*heel,side*5,0),mix);
    }
}
