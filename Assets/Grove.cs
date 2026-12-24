using UnityEngine;
using System.Collections.Generic;
using Random=UnityEngine.Random;

public partial class Sanctuary
{
    Material woods;
    readonly List<Mesh> forestMeshes=new();
    readonly List<Transform> motes=new();
    // Batch the small foliage blocks together, keeping near trees independently hideable.
    class GroveBatch {
        readonly Vector3[] cube,normals;
        readonly int[] indices;
        readonly List<Vector3> positions=new(),directions=new();
        readonly List<int> triangles=new();
        readonly List<Color> colors=new();
        public GroveBatch(Mesh mesh){cube=mesh.vertices; normals=mesh.normals; indices=mesh.triangles;}
        public void Block(Vector3 p,Vector3 size,string hex,float yaw=0,float tilt=0,float mode=.5f){
            var rotation=Quaternion.Euler(tilt,yaw,0);
            Color c=ColorOf(hex).linear; c.a=mode;
            int start=positions.Count;
            foreach(int index in indices) triangles.Add(start+index);
            for(int i=0;i<cube.Length;i++){
                positions.Add(p+rotation*Vector3.Scale(size,cube[i]));
                directions.Add(rotation*normals[i]); colors.Add(c);
            }
        }
        public Mesh Finish(){
            var mesh=new Mesh{name="Mata",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            mesh.SetVertices(positions);mesh.SetNormals(directions);mesh.SetColors(colors);mesh.SetTriangles(triangles,0);
            positions.Clear(); directions.Clear(); colors.Clear(); triangles.Clear();
            return mesh;
        }
    }
    void Place(GroveBatch b,Vector3 at,bool hide=false){
        var t=Node(terrain,hide?"Árvore":"Sub-bosque",at);
        Mesh mesh=b.Finish();forestMeshes.Add(mesh);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=woods;
        if(hide) scenery.Add(t);
    }
    static float R(float low,float high)=>Random.Range(low,high);
    void Stage(){
        var state=Random.state; Random.InitState(321);
        terrain=Node(transform,"Mata das Brumas",Vector3.zero);
        woods=new Material(Resources.Load<Shader>("Grove"));
        var source=GameObject.CreatePrimitive(PrimitiveType.Cube);
        var b=new GroveBatch(source.GetComponent<MeshFilter>().sharedMesh);
        Destroy(source);
        b.Block(V(0,-.16f,0),V(56,.31f,56),"ffffff",mode:0);
        for(int i=0;i<480;i++){
            var spot=Dir(R(0,360))*Mathf.Sqrt(Random.value)*7.8f;
            float a=R(0,360);
            b.Block(spot,V(R(.055f,.17f),.014f,.056f),i%8==0?"b67a3d":"504044",a);
            if(spot.magnitude>5.8f||i%12==0) Grass(b,spot,R(.08f,.22f));
        }
        Place(b,Vector3.zero);
        for(int i=0;i<3;i++) Chapel(b,45+i*120);
        for(int ring=0;ring<4;ring++){
            int count=ring==0?18:30+ring*9;
            for(int i=0;i<count;i++){
                float a=360f*(i+R(-.24f,.24f))/count+ring*7;
                var pos=Dir(a)*(8.85f+ring*3.75f+R(-.42f,.69f));
                if(ring==0&&Mathf.Abs(Mathf.Repeat(a+15,120)-60)<17) continue;
                Tree(b,R(.55f,1.24f),ring);
                if(ring<2) Place(b,pos,true);
                else Place(b,pos);
            }
        }
        for(int i=0;i<190;i++){
            float a=R(0,360);
            Vector3 p=Dir(a)*R(7.45f,11.9f);
            float h=R(.22f,.95f);
            b.Block(p,V(h*1.48f,h,h),"394c49",a);
            b.Block(p+Vector3.up*h*.47f,V(h*1.39f,.09f,h*.95f),"3d5753",a);
            Grass(b,p+Vector3.up*h*.42f,R(.28f,.78f));
            if(i%3==0) Fern(b,p,h+.24f);
            if(i%14==0) Mushrooms(b,Dir(a)*R(7.34f,7.85f));
        }
        Place(b,Vector3.zero);
        for(int i=0;i<72;i++){
            float size=R(.014f,.037f);
            motes.Add(Box(terrain,Dir(i*137.5f)*R(6.9f,11.6f),Vector3.one*size,"+ffbe66"));
        }
        DriftLights(); Random.state=state;
    }
    void Tree(GroveBatch b,float w,int ring){
        float a=R(0,360),h=R(5.2f,9.7f);
        string bark=Random.value>.5f?"4e3935":"3b3031";
        b.Block(V(0,h*.5f,0),V(w,h,w),bark,a);
        b.Block(V(0,h*.5f,0),V(w*.95f,h,w*.96f),"473532",a+45);
        for(int j=0;j<5;j++){
            float angle=a+72*j;
            var d=Dir(angle);
            b.Block(d*w*.44f+Vector3.up*h*.36f,V(.16f,h*.74f,w*.27f),j%2==0?"614437":"322932",angle);
            b.Block(d*w*.79f+Vector3.up*.32f,V(w*.46f,.43f,w*1.12f),"454132",angle,29);
            float y=R(3.5f,5.9f);
            b.Block(d*.94f+Vector3.up*y,V(.42f,.51f,2.6f),bark,angle,-35);
            Vector3 crown=d*1.74f+Vector3.up*(y+.88f);
            b.Block(crown,V(3.1f,1.24f,2.8f),"142836",angle);
            for(int k=0;k<4;k++){
                var leaf=crown+Dir(90*k)*1.24f;
                b.Block(leaf,V(1.48f,R(.65f,1.45f),1.69f),k%2==0?"314848":"172d35",angle);
                if(ring<2&&Random.value<.45f){
                    float len=R(.7f,2.25f);
                    b.Block(leaf-Vector3.up*len*.5f,V(.058f,len,.065f),"405e30");
                    for(int m=0;m<5;m++)
                        b.Block(leaf-Vector3.up*(len*(m+1)/5),V(.16f,.21f,.1f),"616947",m*111,45);
                }
            }
        }
        if(ring==0){
            for(int j=0;j<8;j++){
                float angle=a+j*45;
                b.Block(Dir(angle)*w*.54f+Vector3.up*.38f,V(.31f,R(.6f,1.65f),.22f),"36484a",angle);
            }
        }
    }
    void Grass(GroveBatch b,Vector3 p,float h){
        for(int k=0;k<7;k++){
            float a=k*51;
            b.Block(p+Dir(a)*h*.31f+Vector3.up*h*.34f,V(.14f*h,R(.57f,1.2f)*h,.09f*h),k%2==0?"7a8d69":"325a54",a,R(12,49));
        }
    }
    void Fern(GroveBatch b,Vector3 p,float h){
        for(int j=0;j<6;j++){
            float a=j*60;
            for(int k=0;k<5;k++){
                float t=(k+1)*.2f;
                b.Block(p+h*(Dir(a)*t+Vector3.up*(.45f+.48f*Mathf.Sin(t*2.5f))),V(.29f-.038f*k,.069f,.24f)*h,k<3?"2e514c":"637d58",a,60-25*k);
            }
        }
    }
    void Mushrooms(GroveBatch b,Vector3 p){
        for(int j=0;j<4;j++){
            float h=R(.14f,.37f);
            var stem=p+Dir(93*j)*R(.12f,.39f);
            b.Block(stem+Vector3.up*h*.5f,V(.071f,h,.071f),"dfc99a");
            b.Block(stem+Vector3.up*h,V(h,.09f,h),"b7442a",j*32,0,1);
            b.Block(stem+Vector3.up*(h+.067f),V(h*.63f,.07f,h*.63f),"ef8d46",j*32,0,1);
        }
    }
    void DriftLights(){
        Flicker();
        for(int i=0;i<motes.Count;i++){
            var t=motes[i]; var p=t.position;
            p.y=1.36f+Mathf.Sin(i*7.1f)+.26f*Mathf.Sin(Time.time+i);
            t.position=p;
        }
    }
}


