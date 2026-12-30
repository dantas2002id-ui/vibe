using UnityEngine;
using System.Collections.Generic;

public partial class Sanctuary {
    const string Skin="edaa79", Linen="ecd2a5", Vest="703f2d", Hair="2d1d24", Pants="423842", Moss="747243", Seam="c18749";
    Transform neck,skull,hipsRig,tails;
    readonly Transform[] shins=new Transform[2],clavicles=new Transform[2];
    // Tapered locks with a swept spine and a faceted highlight.
    void LockOfHair(Transform head,Vector3 a,Vector3 b,Vector3 c,float radius,string dye){
        var pts=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
        for(int j=0;j<=5;j++){
            float u=j/5f;
            Vector3 p=Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(b,c,u),u);
            Quaternion q=Quaternion.LookRotation(Vector3.Lerp(b-a,c-b,u),Vector3.forward);
            for(int k=0;k<6;k++){
                float angle=k*Mathf.PI/3;
                pts.Add(p+q*V(Mathf.Cos(angle),Mathf.Sin(angle)*.78f,0)*radius*(1-u*u));
                uv.Add(new Vector2(k*.02f,u));
                if(j==0)continue;
                int n=j*6+k,m=j*6+(k+1)%6;
                tris.AddRange(new[]{n-6,m-6,n,m-6,m,n});
            }
        }
        Surface(head,"Mecha",Vector3.zero,dye,pts,uv,tris);
    }
    void FacePlanes(Transform h){
        var vertices=new List<Vector3>();
        var uv=new List<Vector2>();
        var indices=new List<int>();
        // Height, half-width, front and rear extents in head space.
        Vector4[] shape={
            new(-.018f,.045f,.126f,-.027f),new(.002f,.081f,.146f,-.066f),
            new(.035f,.114f,.151f,-.096f),new(.069f,.131f,.15f,-.114f),
            new(.098f,.144f,.166f,-.128f),new(.121f,.143f,.16f,-.131f),
            new(.151f,.146f,.17f,-.135f),new(.212f,.15f,.163f,-.142f),
            new(.278f,.13f,.148f,-.121f),new(.32f,.072f,.087f,-.064f)
        };
        const int sides=NeckSides;
        for(int j=0;j<shape.Length;j++){
            var r=shape[j];
            for(int k=0;k<=sides;k++){
                float a=(k/(float)sides-.5f)*2*Mathf.PI;
                float x=Mathf.Sin(a)*r.y, z=Mathf.Cos(a);
                float cheek=j==4?.006f*Mathf.Sin(2*a)*Mathf.Sin(2*a):0;
                float front=r.z*Mathf.Pow(Mathf.Max(z,0),.68f)+cheek;
                vertices.Add(V(x,r.x,z<0?-z*r.w:front));
                uv.Add(new Vector2(x,r.x));
                int n=vertices.Count-1;
                if(j>0&&k>0)indices.AddRange(new[]{n-sides-2,n-sides-1,n-1,n-sides-1,n,n-1});
            }
        }
        for(int i=0;i<sides;i++)jawLine[i]=vertices[(i+sides/2)%sides];
        Paint("efab78").SetFloat("_Finish",7);
        Surface(h,"Rosto",Vector3.zero,"efab78",vertices,uv,indices);
    }
    void Portrait(Transform t){
        neck=Node(t,"Cervical",V(0,1.358f,0));
        skull=Node(neck,"Olhar",V(0,.117f,0));
        var h=skull;
        FacePlanes(h);
        for(int i=-1;i<=1;i+=2){
            Forge(h,V(i*.143f,.088f,.006f),.026f,.032f,Skin,-.047f,.44f,.008f,1,.053f,.74f,.058f,0);
            Box(h,V(i*.156f,.097f,.026f),V(.018f,.052f,.021f),"b96345",i*28);
            Box(h,V(i*.018f,.078f,.17f),V(.013f,.006f,.013f),"9b5037",i*23);
        }
        Forge(h,V(0,.082f,.166f),.019f,.025f,"db8c61",-.012f,.5f,0,1,.061f,.16f);
        Box(h,V(0,.04f,.152f),V(.061f,.005f,.01f),"793d31");
        Box(h,V(0,.033f,.15f),V(.044f,.007f,.009f),"d78962");
        Forge(h,V(0,0,-.028f),.164f,.176f,Hair,.166f,.99f,.242f,1.04f,.31f,.84f,.356f,.46f,.37f,0);
        Forge(h,V(0,0,-.081f),.143f,.127f,Hair,.006f,.59f,.088f,.94f,.206f,1,.287f,.83f);
        for(int k=0;k<15;k++){
            float a=1.12f+k*.292f;
            Vector3 r=V(Mathf.Sin(a),0,Mathf.Cos(a));
            LockOfHair(h,r*.108f+V(0,.254f,-.018f),r*.209f+V(0,.16f,-.028f),r*.16f+V(-.02f,.024f+.029f*(k%3),-.061f),.043f,k%3==0?"54302a":Hair);
        }
        for(int i=0;i<8;i++){
            float z=.145f-.038f*i;
            LockOfHair(h,V(.073f,.255f,z),V(-.066f,.437f-.012f*Mathf.Abs(3-i),z+.076f),V(-.205f,.21f+.032f*(i%3),z-.012f),.055f,i%2==0?"46262a":"362126");
        }
        LockOfHair(h,V(-.017f,.277f,.14f),V(-.129f,.284f,.169f),V(-.149f,.147f,.078f),.038f,"512c25");
        LockOfHair(h,V(.097f,.263f,.145f),V(.156f,.242f,.158f),V(.133f,.155f,.093f),.026f,"3e2525");
        LockOfHair(h,V(.046f,.29f,.158f),V(-.082f,.272f,.229f),V(-.067f,.157f,.169f),.041f,Hair);
        LockOfHair(h,V(.042f,.266f,.159f),V(.055f,.216f,.207f),V(.005f,.167f,.184f),.025f,"41232a");
        LockOfHair(h,V(.063f,.26f,.142f),V(.187f,.293f,.146f),V(.161f,.164f,.097f),.046f,Hair);
    }
    void Wanderer(Fighter f,Transform t){
        foreach(var color in new[]{Skin,"db8c61","da8e61","f4d4ad","ac5841"})Paint(color).SetFloat("_Finish",5);
        foreach(var color in new[]{Hair,"54302a","46262a","362126","41232a"})Paint(color).SetFloat("_Finish",6);
        foreach(var fabric in new[]{Linen,"e1b98a","c58c5d","ac724c"})Paint(fabric).SetFloat("_Finish",11);
        foreach(var fabric in new[]{Pants,"362f39",Moss,"94844d"})Paint(fabric).SetFloat("_Finish",15);
        foreach(var leather in new[]{"55332a","90573b","593428","482824","8e5b3e"})Paint(leather).SetFloat("_Finish",16);
        Portrait(t);
        hipsRig=Node(t,"Bacia",V(0,.84f,0));
        Forge(hipsRig,Vector3.zero,.192f,.146f,Pants,-.124f,.8f,-.041f,1.03f,.091f,.94f);
        Tailor(t);
        MakeNeck(t);
        Paint("edaa78").SetFloat("_Finish",10);
        for(int j=0;j<2;j++){
            float s=j*2-1;
            var shoulder=clavicles[j]=Node(t,"Ombro",Vector3.zero);
            arms[j]=new LimbSkin(this,t,"Manga e braço",20,true,(6,Linen),(7,"c58c5d"),(9,"e1b98a"),(10,"ac724c"),(19,"edaa78"));
            legs[j]=new LimbSkin(this,t,"Calça",11,false,(2,Pants),(3,"362f39"),(10,Pants));
            var hand=f.gloves[j]=Node(t,"Mão",Vector3.zero);
            Forge(hand,Vector3.zero,.049f,.061f,Skin,-.055f,0,-.044f,.71f,-.023f,.97f,.021f,1,.043f,.86f,.054f,.58f,.056f,0);
            for(int k=0;k<4;k++){
                float size=1-.06f*Mathf.Abs(k-2);
                Forge(hand,V(-s*.024f,.011f,(k-1.5f)*.026f),.026f,.014f,Skin,-.034f,0,-.019f,size,.021f,size,.037f,.76f,.042f,0);
            }
            Forge(hand,V(-s*.042f,.006f,.024f),.019f,.022f,Skin,-.041f,0,-.023f,1,.018f,.88f,.033f,.61f,.037f,0).localRotation=Quaternion.Euler(-38,0,s*9);
            f.thighs[j]=Node(t,"Coxa",Vector3.zero);
            if(j==1)Box(f.thighs[j],V(.026f,.32f,.096f),V(.096f,.25f,.018f),"8e5b3e",16);
            var shin=shins[j]=Node(t,"Canela",Vector3.zero);
            Forge(shin,Vector3.zero,.083f,.09f,"55332a",-.06f,.94f,.27f,.95f,.57f,1.11f,.62f,1.18f,.68f,1.18f);
            for(int k=0;k<2;k++)Forge(shin,Vector3.zero,.087f,.098f,"90573b",.14f+k*.4f,1.03f,.21f+k*.4f,1.05f);
            var boot=f.feet[j]=Node(t,"Bota",Vector3.zero);
            Forge(boot,V(0,-.175f,.044f),.089f,.157f,"593428",-.07f,.98f,-.01f,1,.037f,.82f,.068f,.53f,.071f,0);
            Forge(boot,V(0,-.175f,.044f),.092f,.161f,"2e2024",-.073f,1,-.047f,1);
        }
        Forge(hipsRig,Vector3.zero,.209f,.163f,Moss,-.01f,1.01f,.012f,1.06f,.055f,.99f,.076f,1.03f,.104f,.96f);
        Forge(hipsRig,Vector3.zero,.21f,.166f,"482824",.095f,1.02f,.17f,1);
        Box(hipsRig,V(0,.13f,.173f),V(.11f,.081f,.025f),Gold);
        Box(hipsRig,V(0,.13f,.188f),V(.08f,.054f,.009f),"432c24");
        tails=Node(hipsRig,"Faixa",V(-.195f,.06f,.074f));
        for(int i=0;i<2;i++)Box(tails,V(-.022f*i,-.19f+.05f*i,.065f*i),V(.039f,.43f-.086f*i,.088f),i==0?Moss:"94844d").localRotation=Quaternion.Euler(i*14,0,-10);
    }

    float Running(Fighter f)=>f==hero&&f.move==Move.Idle&&!leftDown?Ease((f.velocity.magnitude-1.2f)/3.4f):0;
    void Spine(Fighter f,float stride,float speed,float lateral,float tuck){
        float phase=Mathf.Cos(f.step)*speed;
        float breath=natural?Mathf.Sin(Time.time*2.12f)+.12f*Mathf.Sin(Time.time*4.24f):Mathf.Sin(Time.time*3.7f);
        float free=f.hp==0?0:1-tuck;
        float swing=stride*Vector3.Dot(f.velocity,f.root.forward)/4.6f;
        var rotation=f.body.localRotation;
        var neutral=Quaternion.Slerp(Quaternion.identity,Quaternion.Inverse(rotation),free);
        bool armored=f==guard;
        var pelvis=Quaternion.Slerp(Quaternion.identity,neutral,.76f)*Quaternion.Euler(0,-13*swing+9*lateral,-6*phase);
        if(armored)PivotPlate(armorHip,Vector3.up*.84f,pelvis,Vector3.zero);
        else hipsRig.localRotation=pelvis;
        // Rotate the cervical chain, never translate the head off its socket.
        var glance=Quaternion.Slerp(Quaternion.identity,neutral,.81f)*Quaternion.Euler(3+2*phase,-3*stride,-4*lateral);
        if(armored)PivotPlate(helmRig,Vector3.up*1.43f,Quaternion.Slerp(Quaternion.identity,glance,.72f),Vector3.zero);
        else {
            if(onTrail)glance*=Quaternion.Euler(4*crouch,22*lookTurn,0);
            var baseTurn=Quaternion.Euler(11*speed+2*breath,0,-3*phase);
            if(natural)glance*=Quaternion.Euler(-1.25f*phase,3.1f*swing+.86f*breath,-1.75f*stride);
            neck.localRotation=Quaternion.Slerp(baseTurn,Quaternion.Euler(48,-12,20),tuck);
            skull.localRotation=Quaternion.Slerp(Quaternion.Inverse(baseTurn)*glance,Quaternion.Euler(20,-7,0),tuck);
            if(tuck>0){
                hipsRig.localRotation=Quaternion.Slerp(hipsRig.localRotation,Quaternion.Euler(-29,0,0),tuck);
            }
            tails.localRotation=Quaternion.Euler(12+32*speed+14*phase,0,-6-9*stride);
        }
        for(int i=0;i<2;i++){
            float side=i*2-1;
            if(armored&&!common){
                var aim=fistAim[i];
                float push=Mathf.Clamp(aim.z-.43f,-.5f,.76f);
                guardShoulders[i]=V(side*(.335f-.056f*raisedFists),1.25f+.074f*raisedFists+.028f*phase*side,.041f+.156f*push-.047f*swing*side);
                continue;
            }
            var target=f.arm.localPosition+f.arm.localRotation*V(0,0,i==1?.365f:.168f);
            float lift=Mathf.Clamp(target.y-1,-.18f,.5f);
            float forward=Mathf.Clamp(target.z-.31f,-.25f,.36f);
            if(i==0&&IsSpell(f.move))forward=.26f*Ease(f.age/.18f);
            if(!armored&&onTrail){lift=air*.45f; forward=-side*.1f*stride;}
            var moving=V(side*(.242f-.06f*forward),1.26f+.16f*lift+.035f*phase*side+.013f*breath,.32f*forward-.046f*swing*side+.012f);
            if(armored){
                guardShoulders[i]=V(side*(common?.305f:.34f),1.246f,common?0:.046f)+.79f*(moving-V(side*.242f,1.26f,0));
                continue;
            }
            if(f.move==Move.Idle){
                float run=Running(f)*(onTrail?1-air:1);
                float swingArm=-side*(.92f*stride+.08f*phase);
                var relaxed=V(side*.244f,1.255f+.007f*phase*side+.003f*breath,.012f+.021f*swingArm);
                moving=Vector3.Lerp(moving,relaxed,run);
            }
            clavicles[i].localPosition=Vector3.Lerp(moving,V(.211f*side,1.29f,.102f),tuck);
        }
    }
    void Leg(Fighter f,int i,float side){
        var foot=f.feet[i];
        Vector3 ankle=foot.localPosition+foot.localRotation*V(0,-.137f,0);
        bool armored=f==guard;
        var rotation=armored?armorHip.localRotation:hipsRig.localRotation;
        Vector3 hip=Vector3.up*.84f+rotation*V(side*(armored?.124f:.102f),0,0);
        Vector3 line=hip-ankle;
        Vector3 bend=Vector3.ProjectOnPlane(rotation*V(side*.24f,0,1),line).normalized;
        Vector3 knee=Vector3.Lerp(ankle,hip,.49f)+bend*Mathf.Sqrt(Mathf.Max(.003f,.145f-line.sqrMagnitude*.25f));
        if(armored){
            var shin=greaves[i];
            Join(shin,ankle,knee);
            var scale=shin.localScale;
            scale.y/=.317f;
            shin.localScale=scale;
            shin.localPosition=ankle+shin.localRotation*Vector3.up*(.137f*scale.y);
        }else{
            Trouser(i,ankle,knee,hip);
            Join(shins[i],ankle,knee);
        }
        Join(f.thighs[i],knee,hip);
    }
}
