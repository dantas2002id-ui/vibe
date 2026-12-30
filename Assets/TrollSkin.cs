using UnityEngine;
using System.Collections.Generic;

public partial class Sanctuary {
    // Surface nets on a body-local distance field. Each crossed edge emits one quad.
    // All bones contribute before meshing, so joints have no caps or exposed ends.
    sealed class TrollSkin {
        const float Cell=.027f;
        const int N=86, Plane=N*N, Count=Plane*108;
        static readonly Vector3 origin=new Vector3(-43,-24,-43)*Cell;
        readonly float[] field=new float[Count],fabric=new float[Count];
        readonly int[] lookup=new int[Count],inside=new int[Count];
        readonly List<Vector3> points=new(18000);
        readonly List<Vector2> uv=new(18000);
        readonly List<int> indices=new(104000);
        readonly Mesh mesh;
        int total;
        public TrollSkin(Sanctuary owner,Transform parent){
            mesh=new Mesh{name="Pele contínua"};
            mesh.MarkDynamic();
            owner.forestMeshes.Add(mesh);
            parent.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            parent.gameObject.AddComponent<MeshRenderer>().sharedMaterial=owner.Paint("889565");
        }
        public void Begin(){
            System.Array.Fill(field,.3f);
            total=0;
            points.Clear();indices.Clear();uv.Clear();
        }
        // Rounded tapered sweep. The blend width is smaller at bony landmarks.
        public void Sweep(Vector3 a,Vector3 b,float r,float end,float blend=.035f,float cloth=0,float hem=0){
            a=(a-origin)/Cell;b=(b-origin)/Cell;
            float pad=Mathf.Max(r,end)/Cell+3;
            int x0=Mathf.Max(2,(int)(Mathf.Min(a.x,b.x)-pad)),x1=Mathf.Min(N-3,(int)(Mathf.Max(a.x,b.x)+pad));
            int y0=Mathf.Max(2,(int)(Mathf.Min(a.y,b.y)-pad)),y1=Mathf.Min(105,(int)(Mathf.Max(a.y,b.y)+pad));
            int z0=Mathf.Max(2,(int)(Mathf.Min(a.z,b.z)-pad)),z1=Mathf.Min(N-3,(int)(Mathf.Max(a.z,b.z)+pad));
            float extent=Mathf.Max(r,end)+Mathf.Max(blend,.053f);
            float maxSq=extent*extent/(Cell*Cell);
            Vector3 d=b-a;
            float inv=1/Mathf.Max(.00001f,d.sqrMagnitude);
            for(int y=y0;y<=y1;y++)for(int z=z0;z<=z1;z++){
                int index=y*Plane+z*N+x0;
                float dy=y-a.y,dz=z-a.z,dot=dy*d.y+dz*d.z;
                for(int x=x0;x<=x1;x++,index++){
                    float dx=x-a.x,t=Mathf.Clamp01((dx*d.x+dot)*inv);
                    float px=dx-t*d.x,py=dy-t*d.y,pz=dz-t*d.z;
                    float sq=px*px+py*py+pz*pz;
                    if(sq>maxSq)continue;
                    float dist=Mathf.Sqrt(sq)*Cell-r-(end-r)*t;
                    float old=field[index];
                    if(dist>=old+blend)continue;
                    float h=Mathf.Clamp01(.5f+.5f*(old-dist)/blend);
                    float value=old+(dist-old)*h-blend*h*(1-h);
                    if(old>=0&&value<0)inside[total++]=index;
                    field[index]=value;
                    float label=cloth+(hem-cloth)*t;
                    fabric[index]=old>=.299f?label:fabric[index]+(label-fabric[index])*h;
                }
            }
        }
        static void Cross(float a,float b,Vector3 start,Vector3 axis,ref Vector3 sum,ref int hits){
            if((a<0)==(b<0))return;
            sum+=start+axis*(a/(a-b));hits++;
        }
        int Vertex(int i){
            if(lookup[i]!=0)return lookup[i]-1;
            Vector3 sum=Vector3.zero;
            int hits=0;
            float cloth=0;
            for(int j=0;j<4;j++){
                int a=j&1,b=j>>1;
                int x=i+a*N+b*Plane,y=i+a+b*N,z=i+a+b*Plane;
                Cross(field[x],field[x+1],V(0,b,a),Vector3.right,ref sum,ref hits);
                Cross(field[y],field[y+Plane],V(a,0,b),Vector3.up,ref sum,ref hits);
                Cross(field[z],field[z+N],V(a,b,0),Vector3.forward,ref sum,ref hits);
                cloth+=fabric[x]+fabric[x+1];
            }
            var p=origin+Cell*(V(i%N,i/Plane,(i/N)%N)+sum/hits);
            int id=points.Count;
            points.Add(p);
            uv.Add(new Vector2(cloth*.125f,p.y));
            lookup[i]=id+1;
            return id;
        }
        void Quad(int i,int u,int v){
            int a=Vertex(i),b=Vertex(i-u),c=Vertex(i-u-v),d=Vertex(i-v);
            indices.Add(a);indices.Add(b);indices.Add(c);
            indices.Add(a);indices.Add(c);indices.Add(d);
        }
        // Test only. Count connected components on actual rendered triangles.
        public bool Connected(){
            if(points.Count==0)return false;
            var roots=new int[points.Count];
            for(int i=0;i<roots.Length;i++)roots[i]=i;
            int Find(int i){
                while(roots[i]!=i){roots[i]=roots[roots[i]];i=roots[i];}
                return i;
            }
            for(int i=0;i<indices.Count;i+=3){
                int root=Find(indices[i]);
                roots[Find(indices[i+1])]=root;
                roots[Find(indices[i+2])]=root;
            }
            for(int i=0;i<roots.Length;i++){
                if(Find(i)!=Find(0)||!(points[i].sqrMagnitude<20))return false;
            }
            return true;
        }
        public void Finish(){
            System.Array.Clear(lookup,0,Count);
            for(int k=0;k<total;k++){
                int i=inside[k];
                if(field[i+1]>=0)Quad(i,Plane,N);
                if(field[i-1]>=0)Quad(i-1,N,Plane);
                if(field[i+Plane]>=0)Quad(i,N,1);
                if(field[i-Plane]>=0)Quad(i-Plane,1,N);
                if(field[i+N]>=0)Quad(i,1,Plane);
                if(field[i-N]>=0)Quad(i-N,Plane,1);
            }
            mesh.Clear();
            mesh.SetVertices(points);mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
        }
    }
}
