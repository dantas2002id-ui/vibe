using System.Collections.Generic;
using UnityEngine;

public partial class Sanctuary {
    bool natural;
    Renderer[] originalHead;
    Transform studyHead;
    void InitStudy(){
        Shader.SetGlobalTexture("_Scan",Resources.Load<Texture2D>("Materials"));
        Shader.SetGlobalTexture("_Portrait",Resources.Load<Texture2D>("Portrait"));
        originalHead=skull.GetComponentsInChildren<Renderer>();
        studyHead=Node(skull,"Estudo de anatomia",Vector3.zero);
        SculptFace();SculptHair();InitAtmosphere();
        SetStudy(!System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-pixel"));
    }
    void SetStudy(bool enabled){
        natural=enabled;
        Shader.SetGlobalFloat("_Natural",natural?1:0);
        foreach(var r in originalHead)r.enabled=!natural;
        studyHead.gameObject.SetActive(natural);
        skull.localScale=natural?V(.689f,.746f,.724f):Vector3.one;
        supportMesh.Clear();
        SetAtmosphere();
    }
    static float Contour(float x,float y,float a,float b,float w,float h){
        float u=(x-a)/w,v=(y-b)/h;
        return Mathf.Exp(-u*u-v*v);
    }
    void SculptFace(){
        const int sections=128;
        var verts=new List<Vector3>();var tex=new List<Vector2>();var tri=new List<int>();
        // Cross sections from chin to crown, then shape the sockets, lips and nasal bridge.
        Vector4[] rings={
            new(-.018f,.045f,.126f,-.027f),new(-.005f,.072f,.153f,-.056f),
            new(.023f,.108f,.156f,-.092f),new(.056f,.124f,.155f,-.127f),
            new(.092f,.137f,.15f,-.145f),new(.126f,.138f,.149f,-.159f),
            new(.16f,.135f,.158f,-.16f),new(.21f,.136f,.152f,-.159f),
            new(.253f,.123f,.132f,-.133f),new(.31f,.069f,.068f,-.077f),new(.322f,0,0,0)};
        for(int j=0;j<=100;j++){
            int row=Mathf.Min(j/10,9);
            var r=Vector4.Lerp(rings[row],rings[row+1],(j%10==0&&j==100)?1:(j%10)*.1f);
            for(int k=0;k<=sections;k++){
                float a=k*2*Mathf.PI/sections;
                float x=Mathf.Sin(a)*r.y,z=Mathf.Cos(a),y=r.x;
                float u=Mathf.Abs(x);
                float front=r.z*Mathf.Pow(Mathf.Max(z,0),.68f);
                float relief=.042f*Contour(u,y,0,.078f,.022f,.032f)+.021f*Contour(u,y,0,.114f,.016f,.047f);
                relief+=.021f*Contour(u,y,.021f,.072f,.013f,.012f);
                relief+=.013f*Contour(u,y,.079f,.093f,.039f,.026f);
                relief-=.013f*Contour(u,y,.059f,.127f,.034f,.017f);
                relief+=.009f*Contour(u,y,.057f,.152f,.045f,.014f);
                relief+=.008f*Contour(u,y,0,.036f,.049f,.012f)-.004f*Contour(u,y,0,.037f,.041f,.002f);
                Vector3 p=V(x,y,z<0?-z*r.w:front+relief*Ease(z*3));
                if(j==0)p=Vector3.Lerp(jawLine[(k/4)%32],jawLine[(k/4+1)%32],(k%4)*.25f);
                verts.Add(p);
                tex.Add(new Vector2(.5f+x*2.85f,.02f+(y+.017f)*4.01f));
                int n=verts.Count-1;
                if(k*j>0)tri.AddRange(new[]{n-sections-2,n-sections-1,n-1,n-sections-1,n,n-1});
            }
        }
        Paint("d69c76").SetFloat("_Finish",18);
        Surface(studyHead,"Rosto esculpido",Vector3.zero,"d69c76",verts,tex,tri);
        for(int s=-1;s<=1;s+=2){
            Forge(studyHead,V(s*.136f,.098f,-.003f),.022f,.031f,Skin,-.049f,0,-.038f,.76f,.009f,1,.039f,.79f,.049f,0);
            Forge(studyHead,V(s*.151f,.097f,.004f),.008f,.018f,"ad6849",-.025f,0,0,1,.033f,0);
        }
    }
    void SculptHair(){
        var verts=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
        var rng=new System.Random(681);
        float Rnd()=>(float)rng.NextDouble();
        void Lock(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float width){
            float seed=Rnd();
            Vector3 x=Vector3.right;
            for(int j=0;j<=14;j++){
                float u=j/14f,r=1-u;
                Vector3 p=a*(r*r*r)+3*r*u*(r*b+u*c)+u*u*u*d;
                Vector3 tangent=(r*r*(b-a)+2*r*u*(c-b)+u*u*(d-c)).normalized;
                if(j==0)x=Vector3.Cross(tangent,Vector3.forward).normalized;
                x=Vector3.ProjectOnPlane(x,tangent).normalized;
                var y=Vector3.Cross(tangent,x);
                float radius=width*(1-u*u)*(.58f+.53f*Mathf.Sin(Mathf.PI*u));
                int first=verts.Count;
                for(int k=0;k<7;k++){
                    float angle=k*2*Mathf.PI/7;
                    verts.Add(p+radius*(x*Mathf.Cos(angle)+.69f*y*Mathf.Sin(angle)));
                    uv.Add(new Vector2(k/7f+seed,u));
                    if(j==0)continue;
                    int n=first+k,m=first+(k+1)%7;
                    tri.AddRange(new[]{n-7,m-7,n,m-7,m,n});
                }
            }
        }
        Forge(studyHead,V(0,0,-.024f),.152f,.167f,Hair,.195f,.97f,.265f,.94f,.312f,.67f,.342f,0);
        Forge(studyHead,V(0,0,-.092f),.142f,.101f,Hair,.016f,.48f,.104f,.96f,.202f,1,.291f,.72f);
        for(int i=0;i<360;i++){
            float a=1.05f+4.17f*Rnd();
            var v=V(Mathf.Sin(a),0,Mathf.Cos(a));
            float l=Rnd();
            Lock(v*.081f+V(0,.262f,-.019f),v*(.16f+.045f*l)+V(-.016f,.31f,-.018f),
                v*.148f+V(.015f,.14f,-.034f),v*(.146f+.044f*l)+V(-.013f,.012f+.065f*l+.061f*v.z,-.053f),i<110?.021f:.004f);
        }
        for(int i=0;i<355;i++){
            float z=.112f-.224f*Rnd(),l=Rnd(),s=Rnd()<.93f?-1:1;
            var a=V(.046f+.076f*(Rnd()-.5f),.24f,z);
            var b=V(.023f+s*.056f,.329f+.047f*l,z+.071f);
            var c=V(s*(.121f+.069f*l),.302f+.056f*Rnd(),z+.057f);
            var d=V(s*(.13f+.035f*l),.193f+.085f*Rnd(),z-.019f);
            if(i<14){b.z=.216f;c=V(-.054f+.033f*l,.232f,.16f);d=V(-.031f+.072f*l,.16f+.054f*l,.167f);}
            Lock(a,b,c,d,i%4==0?.024f:.004f+.002f*Rnd());
        }
        Paint("38221b").SetFloat("_Finish",19);
        var mesh=new Mesh{name="Fios",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();forestMeshes.Add(mesh);
        var hair=Node(studyHead,"Cabelo",Vector3.zero);
        hair.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        hair.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint("38221b");
    }
}
