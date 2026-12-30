using UnityEngine;
using System.Collections.Generic;

public partial class Sanctuary
{
    const string Steel="8fa4b8",Iron="50617a",BlackSteel="39435a",Edge="cfdeed",Gold="d6a657";
    const string Wine="8e2034",Azure="146178",Mail="373849",Leather="533533";

    Transform Surface(Transform parent,string name,Vector3 at,string material,List<Vector3> points,List<Vector2> uv,List<int> faces){
        var mesh=new Mesh{name=name};
        mesh.SetVertices(points); mesh.SetUVs(0,uv); mesh.SetTriangles(faces,0); mesh.RecalculateNormals();
        forestMeshes.Add(mesh);
        var t=Node(parent,name,at);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(material);
        return t;
    }
    // Each pair defines the height and radius of one cross-section of the plate.
    Transform Forge(Transform parent,Vector3 p,float width,float depth,string finish,params float[] profile){
        var points=new List<Vector3>();var uv=new List<Vector2>();var indices=new List<int>();
        bool etched=finish==Cuirass||finish==Blued||finish==Burnished;
        const int sides=12;
        for(int row=0;row<profile.Length-2;row+=2){
            for(int k=0;k<sides;k++){
                int index=points.Count;
                for(int j=0;j<4;j++){
                    int level=row+(j/2)*2;
                    float u=(k+(j%2))/(float)sides;
                    float a=u*2*Mathf.PI;
                    float radius=profile[level+1];
                    points.Add(V(width*radius*Mathf.Sin(a),profile[level],depth*radius*Mathf.Cos(a)));
                    uv.Add(new Vector2(u,etched?Mathf.InverseLerp(profile[0],profile[profile.Length-2],profile[level]):profile[level]));
                }
                indices.AddRange(new[]{index,index+1,index+2,index+1,index+3,index+2});
            }
        }
        return Surface(parent,"Forja",p,finish,points,uv,indices);
    }
    Transform Cowl(Transform parent,string color){
        var pts=new List<Vector3>();var uv=new List<Vector2>();var faces=new List<int>();
        for(int y=0;y<=8;y++) for(int x=0;x<=16;x++){
            float u=x/16f,v=y/8f,side=u*2-1;
            float hem=y==8?(.045f*Mathf.Sin(x*2.4f)+.09f*side*side):0;
            pts.Add(V(side*(.235f+.119f*v),-.99f*v+hem,.135f*side*side-.036f*Mathf.Cos(23*u+v)-.075f*v));
            uv.Add(new Vector2(u,v));
            if(y==0||x==0)continue;
            int n=pts.Count-1;
            faces.AddRange(new[]{n-18,n-17,n,n-18,n,n-1});
        }
        string key=color==Azure?"125371":"872038";
        Paint(key).SetFloat("_Finish",4);
        return Surface(parent,"Manto",V(0,1.4f,-.178f),key,pts,uv,faces);
    }
    void Dress(Fighter f,bool boss){
        var t=f.body=Node(f.root,boss?"Armadura":"Errante",Vector3.zero);
        if(boss){DressKnight(f,t,boss);MakeTroll(t);}
        else Wanderer(f,t);
        EquipSword(f,t,boss);
    }
    const string Cuirass="36435b",Blued="323c50",Burnished="647186";
    Transform helmRig,armorHip;
    readonly Transform[] pauldrons=new Transform[2],greaves=new Transform[2];
    readonly Vector3[] guardShoulders=new Vector3[2];
    // Keep the original authored coordinates while rotating around a moving joint.
    static void PivotPlate(Transform part,Vector3 pivot,Quaternion rotation,Vector3 offset){
        part.localRotation=rotation;
        part.localPosition=pivot-rotation*pivot+offset;
    }
    void DressKnight(Fighter f,Transform t,bool boss){
        Paint(Blued).SetFloat("_Finish",12);
        Paint(Burnished).SetFloat("_Finish",13);
        Paint(Cuirass).SetFloat("_Finish",14);
        string plate=boss?Blued:Steel, shade=boss?Burnished:BlackSteel, cloth=boss?Wine:Azure;
        float bulk=boss?1.14f:1;
        armorHip=Node(t,"Cintura articulada",Vector3.zero);
        helmRig=Node(t,"Elmo",Vector3.zero);
        // Quilted skirt, articulated waist, breastplate, gorget.
        Forge(armorHip,Vector3.zero,.235f,.17f,Mail,.62f,1.15f,.9f,1,1.12f,.83f);
        Forge(armorHip,Vector3.zero,.21f,.158f,shade,.72f,1.24f,.91f,1,1.12f,1);
        for(int i=0;i<3;i++)
            Forge(t,V(0,.946f+.063f*i,0),.21f,.164f,plate,0,1.04f,.016f,1.04f,.078f,.94f);
        Forge(t,Vector3.zero,.27f*bulk,.208f,Cuirass,1.065f,.77f,1.12f,.89f,1.275f,1,1.39f,.87f,1.43f,.52f);
        Forge(armorHip,Vector3.zero,.224f,.183f,Leather,.89f,1,.973f,1);
        Box(armorHip,V(0,.935f,.185f),V(.106f,.075f,.026f),Gold);
        Box(armorHip,V(-.221f,.896f,.03f),V(.11f,.146f,.163f),Leather);
        Forge(t,Vector3.zero,.202f,.17f,cloth,1.314f,1.17f,1.42f,1.1f,1.477f,.79f);
        Forge(t,Vector3.zero,.192f,.173f,Gold,1.418f,1.08f,1.435f,1.05f);
        f.cape=Cowl(t,cloth);
        // Closed sallet with a recessed visor and a rolled brass rim.
        Forge(helmRig,Vector3.zero,.149f,.158f,Mail,1.385f,1,1.64f,.96f);
        Forge(helmRig,Vector3.zero,.153f,.174f,plate,1.453f,.81f,1.545f,1,1.576f,.98f,1.606f,.85f);
        Forge(helmRig,Vector3.zero,.159f,.183f,"131624",1.572f,1,1.638f,1);
        Forge(helmRig,Vector3.zero,.173f,.199f,plate,1.622f,1.05f,1.68f,.96f,1.763f,.83f,1.81f,.54f,1.836f,0);
        Forge(helmRig,Vector3.zero,.18f,.21f,Gold,1.62f,1,1.64f,.992f);
        Box(helmRig,V(0,1.594f,.178f),V(.19f,.02f,.012f),boss?"+ff532a":"+abedff");
        Box(helmRig,V(0,1.607f,.189f),V(.025f,.183f,.031f),Gold);
        for(int k=0;k<9;k++){
            float a=(k-4)*.34f;
            Box(helmRig,V(0,1.668f+.155f*Mathf.Cos(a),.18f*Mathf.Sin(a)),V(.036f,.032f,.068f),Gold).localRotation=Quaternion.Euler(a*Mathf.Rad2Deg,0,0);
        }
        for(int i=0;i<2;i++){
            float s=i*2-1;
            if(boss){
                horns[i]=Forge(helmRig,V(s*.139f,1.67f,0),.07f,.07f,Gold,0,1,.13f,.68f,.37f,0);
                horns[i].localRotation=Quaternion.Euler(-18,0,-s*34);
            }
            var pad=pauldrons[i]=Node(t,"Ombreira",Vector3.zero);
            for(int j=0;j<3;j++){
                var p=V(s*(.25f*bulk+.035f*j),1.367f-.068f*j,0);
                Forge(pad,p,.161f,.17f,j==1?shade:plate,-.054f,1.02f,.016f,.92f,.097f,.53f,.11f,0);
                Forge(pad,p,.167f,.173f,Gold,-.063f,1,-.045f,1);
                Box(pad,p+V(0,-.015f,-.166f),Vector3.one*.03f,Gold);
            }
            var glove=f.gloves[i]=Node(t,"Manopla",Vector3.zero);
            Box(glove,Vector3.zero,V(.126f,.12f,.134f),Leather);
            Box(glove,V(s*.047f,0,0),V(.058f,.13f,.142f),plate);
            for(int j=-1;j<=1;j++) Box(glove,V(0,.055f,j*.042f),V(.119f,.034f,.032f),shade);
            Box(glove,V(-s*.047f,.012f,.044f),V(.051f,.097f,.057f),Gold);
            var foot=f.feet[i]=Node(t,"Greva",V(s*.133f,.25f,0));
            var shin=greaves[i]=Node(t,"Canela articulada",Vector3.zero);
            Forge(shin,Vector3.zero,.091f,.101f,Iron,-.21f,.74f,-.11f,.83f,.096f,1,.19f,.82f);
            Forge(shin,V(0,.18f,.029f),.1f,.115f,plate,-.076f,.77f,0,1,.063f,.68f,.08f,0);
            Forge(foot,V(0,-.178f,.045f),.095f,.159f,shade,-.067f,1,.01f,.96f,.084f,.52f,.087f,0);
            Box(foot,V(0,-.167f,.124f),V(.166f,.064f,.13f),plate);
            f.thighs[i]=Forge(t,Vector3.zero,.106f,.11f,shade,0,.85f,.51f,1,1,1.04f);
            f.upper[i]=Forge(t,Vector3.zero,.089f,.09f,Mail,0,1.11f,1,.91f);
            f.lower[i]=Forge(t,Vector3.zero,.09f,.088f,plate,-.12f,.08f,0,1.12f,.22f,1,.84f,.73f,1,.8f);
            Forge(f.lower[i],Vector3.zero,.092f,.092f,shade,-.21f,0,-.14f,.7f,0,1.02f,.14f,.88f);
            Forge(f.lower[i],Vector3.zero,.084f,.085f,Gold,.76f,.9f,.86f,.86f);
            Forge(f.lower[i],Vector3.zero,.075f,.08f,shade,.9f,1,1.18f,.94f,1.25f,0);
        }
    }
    void EquipSword(Fighter f,Transform t,bool boss){
        f.arm=Node(t,"Golpe",V(.23f,.87f,.08f));
        if(boss)Box(f.arm,V(0,0,.29f),V(.079f,.077f,.45f),Leather);
        else Forge(f.arm,Vector3.zero,.03f,.03f,Leather,.065f,1.13f,.11f,1,.435f,1,.505f,1.14f).localRotation=Quaternion.Euler(90,0,0);
        Box(f.arm,V(0,0,.048f),Vector3.one*.105f,Gold);
        Box(f.arm,V(0,0,.505f),V(.444f,.065f,.066f),Gold);
        Box(f.arm,V(0,0,.524f),V(.156f,.095f,.142f),Iron);
        var sword=Forge(f.arm,V(0,0,.54f),boss?.118f:.072f,.029f,Edge,0,1,.12f,1.12f,.19f,.98f,1.08f,.65f,1.37f,0);
        sword.localRotation=Quaternion.Euler(90,0,0);
        f.blade=sword.GetComponent<Renderer>();
        Box(f.arm,V(0,.027f,.97f),V(.021f,.009f,.82f),boss?"9c353a":"506685");
    }
    static void Join(Transform link,Vector3 start,Vector3 end){
        Vector3 d=end-start;
        link.localPosition=start;link.localRotation=Quaternion.FromToRotation(Vector3.up,d);
        link.localScale=V(1,Mathf.Max(.01f,d.magnitude),1);
    }
    readonly Vector3[] elbows=new Vector3[2];
    void Articulate(Fighter f,int i,float side,float stride,float tuck){
        var shoulder=Shoulder(f,side);
        Vector3 grip=f.arm.localPosition+f.arm.localRotation*V(0,0,i==1?.365f:.168f);
        if(i==0){
            Vector3 free=V(-.335f-.04f*Mathf.Abs(stride),.865f+tuck*.24f+.09f*Mathf.Abs(stride),.147f-stride*.22f);
            if(IsSpell(f.move)){
                float t=f.age-Windup(f.move);
                float reach=Ease(f.age/.105f)*(1-Ease((t-(f.move==Move.Ice?.025f:.225f))/.16f));
                free=Vector3.Lerp(free,f.body.InverseTransformPoint(Palm-f.root.forward*.085f),reach);
            }
            if(!TwoHands(f))grip=free;
            if(f==hero&&f.move==Move.Idle){
                float run=Running(f);
                float arc=stride*Vector3.Dot(f.velocity,f.root.forward)/4.6f;
                float across=Vector3.Dot(f.velocity,f.root.right)/4.6f;
                var swing=V(-.338f-.112f*Mathf.Abs(across),.824f+.144f*arc+.045f*stride,.09f+.295f*arc-.08f*stride*across);
                grip=Vector3.Lerp(grip,swing,run);
            }
            if(!TwoHands(f)&&f.age<f.blendTime&&f.previousHand!=Vector3.zero)
                grip=Vector3.Lerp(f.previousHand,grip,Ease(f.age/f.blendTime));
            f.freeHand=grip;
        }
        float swingPhase=-side*stride;
        float pump=f==hero&&f.move==Move.Idle?(onTrail?(1-air)*(1-crouch):i==0&&!leftDown?1:0)*Ease((f.velocity.magnitude-1.25f)/3.35f):0;
        Vector3 drivenElbow=shoulder,drivenHand=shoulder;
        if(pump>0){
            // Swing about the lateral axis of the chest. Elbow stays alongside the ribs.
            float lag=side*Mathf.Cos(f.step);
            float upper=3-42*swingPhase;
            float fore=upper-94-9*swingPhase+6*lag;
            drivenElbow=shoulder+Quaternion.Euler(upper,0,side*7)*Vector3.down*.34f;
            drivenHand=drivenElbow+Quaternion.Euler(fore,-side*9,0)*Vector3.down*.34f;
        }
        if(onTrail&&f==hero){
            float swing=swingPhase;
            Vector3 open=V(side*(.321f+.081f*air),.688f+.126f*Mathf.Abs(stride)+.145f*swing,.061f+.354f*swing);
            open+=V(side*.09f*crouch,.16f*crouch,-.22f*crouch);
            open=Vector3.Lerp(open,V(side*.47f,side>0?1.04f:1.41f,-side*.39f),air);
            grip=Vector3.Lerp(open,V(side*.141f,1.078f,.382f),tuck);
            grip=shoulder+Vector3.ClampMagnitude(grip-shoulder,.663f);
        }
        Vector3 axis=grip-shoulder;
        Vector3 bend=Vector3.ProjectOnPlane(V(side*.56f,-1,-.58f),axis).normalized;
        if(f==guard&&!common){
            // Keep the elbow on the outside of the ribs even with a crossed grip.
            Vector3 pole=V(side*1.27f,-.84f,.15f);
            bend=Vector3.ProjectOnPlane(pole,axis).normalized;
        }
        if(tuck>0){
            var fold=Vector3.ProjectOnPlane(V(side*.32f,-1,.52f),axis).normalized;
            bend=Vector3.Slerp(bend,fold,tuck);
        }
        Vector3 elbow=(shoulder+grip)*.5f+bend*Mathf.Sqrt(Mathf.Max(.003f,.1156f-axis.sqrMagnitude*.25f));
        if(pump>0){
            // Interpolate bone directions rather than shortening the bones at gait changes.
            Vector3 forearm=Vector3.Slerp(grip-elbow,drivenHand-drivenElbow,pump);
            elbow=shoulder+Vector3.Slerp(elbow-shoulder,drivenElbow-shoulder,pump);
            grip=elbow+forearm;
        }
        f.gloves[i].localPosition=grip;
        var handPose=onTrail?Quaternion.Euler(65,-side*15,0):i==0&&!TwoHands(f)?Quaternion.Euler(10,0,30):f.arm.localRotation;
        f.gloves[i].localRotation=Quaternion.Slerp(handPose,Quaternion.Euler(84-35*swingPhase,0,-side*12),pump);
        if(i==0)f.freeHand=grip;
        if(f==hero){
            elbows[i]=elbow;
            Sleeve(i,side,shoulder,elbow,grip);
            Leg(f,i,side);
            return;
        }
        Join(f.upper[i],shoulder,elbow);Join(f.lower[i],elbow,grip);
        var pivot=V(side*.305f,1.246f,0);
        var follow=Quaternion.FromToRotation(Vector3.down,elbow-shoulder);
        PivotPlate(pauldrons[i],pivot,Quaternion.Slerp(Quaternion.identity,follow,.46f),shoulder-pivot);
        Leg(f,i,side);
    }
}
