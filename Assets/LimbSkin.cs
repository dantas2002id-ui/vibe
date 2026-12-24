using UnityEngine;
using System.Collections.Generic;

public partial class Sanctuary {
    // Cross sections share their edges through each bend. Keep buffers across poses.
    sealed class LimbSkin {
        const int Sides=12;
        readonly Mesh mesh;
        public Transform Part {get;}
        public Vector3[] Vertices=>points;
        readonly Vector3[] points;
        readonly Vector2[] uv;
        int row;
        public LimbSkin(Sanctuary owner,Transform parent,string name,int rows,bool descending,params (int end,string dye)[] bands){
            points=new Vector3[rows*Sides];
            uv=new Vector2[points.Length];
            var t=owner.Node(parent,name,Vector3.zero);
            Part=t;
            mesh=new Mesh{name=name};
            mesh.MarkDynamic();
            owner.forestMeshes.Add(mesh);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var materials=new Material[bands.Length];
            mesh.vertices=points;
            mesh.subMeshCount=bands.Length;
            int first=0;
            for(int n=0;n<bands.Length;n++){
                var faces=new List<int>();
                for(int j=first;j<bands[n].end;j++)for(int k=0;k<Sides;k++){
                    int a=j*Sides+k,b=j*Sides+(k+1)%Sides;
                    faces.AddRange(new[]{a,b,a+Sides,b,b+Sides,a+Sides});
                }
                if(descending)faces.Reverse();
                mesh.SetTriangles(faces,n);
                first=bands[n].end;
                materials[n]=owner.Paint(bands[n].dye);
            }
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials;
        }
        public void Ring(Vector3 center,Vector3 across,Vector3 front,float width,float depth,float pleat=0){
            for(int k=0;k<Sides;k++){
                float a=k*Mathf.PI/6,x=Mathf.Sin(a),z=Mathf.Cos(a);
                float pinch=1+pleat*Mathf.Sin(4*a+.64f*row);
                points[row*Sides+k]=center+pinch*(across*(width*x)+front*(depth*z));
                uv[row*Sides+k]=new Vector2(k/12f,row*.053f);
            }
            row++;
        }
        public void Apply(){
            mesh.vertices=points;mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateBounds();row=0;
        }
    }
    readonly LimbSkin[] arms=new LimbSkin[2],legs=new LimbSkin[2];
    void Sleeve(int i,float sign,Vector3 a,Vector3 b,Vector3 c){
        var arm=arms[i];
        var up=(a-b).normalized;
        var back=(b-c).normalized;
        var plane=Vector3.Cross(up,back);
        if(plane.sqrMagnitude<.001f)plane=Vector3.ProjectOnPlane(Vector3.right,up);
        var x=plane.normalized;
        var z=Vector3.Cross(x,up);
        var fore=Vector3.Cross(x,back);
        var mid=(z+fore).normalized;
        // Start inside the vest and slope outward onto the upper arm.
        Vector3 seam=V(sign*.16f,1.294f,.001f);
        Vector3 slope=(seam-a).normalized;
        Quaternion swing=Quaternion.FromToRotation(up,slope);
        arm.Ring(seam,swing*x,swing*z,.05f,.072f);
        arm.Ring(Vector3.Lerp(seam,a,.58f)+Vector3.up*.006f,Quaternion.Slerp(Quaternion.identity,swing,.59f)*x,Quaternion.Slerp(Quaternion.identity,swing,.59f)*z,.079f,.09f,.012f);
        arm.Ring(a,x,z,.09f,.098f,.016f);
        arm.Ring(Vector3.Lerp(a,b,.23f),x,z,.09f,.102f,.07f);
        arm.Ring(Vector3.Lerp(a,b,.49f),x,z,.084f,.092f,.05f);
        arm.Ring(Vector3.Lerp(a,b,.62f),x,z,.076f,.081f,.12f);
        arm.Ring(Vector3.Lerp(a,b,.66f),x,z,.091f,.094f,.055f);
        arm.Ring(Vector3.Lerp(a,b,.74f),x,z,.087f,.088f,.04f);
        arm.Ring(Vector3.Lerp(a,b,.78f),x,z,.091f,.09f,.07f);
        arm.Ring(Vector3.Lerp(a,b,.84f),x,z,.083f,.084f,.055f);
        arm.Ring(Vector3.Lerp(a,b,.845f),x,z,.06f,.06f);
        // Round the outside of the elbow, compress the crease on the inside.
        float flex=.5f*(1-Vector3.Dot(up,back));
        arm.Ring(b+up*.029f,x,(z+mid).normalized,.059f,.058f-.01f*flex);
        arm.Ring(b+mid*(.004f+.009f*flex),x,mid,.058f,.057f-.009f*flex);
        arm.Ring(b-back*.029f,x,(mid+fore).normalized,.059f,.059f-.01f*flex);
        arm.Ring(Vector3.Lerp(b,c,.16f),x,fore,.059f,.066f);
        arm.Ring(Vector3.Lerp(b,c,.32f),x,fore,.058f,.062f);
        arm.Ring(Vector3.Lerp(b,c,.59f),x,fore,.047f,.052f);
        arm.Ring(Vector3.Lerp(b,c,.84f),x,fore,.039f,.037f);
        arm.Ring(c+back*.027f,x,fore,.041f,.037f);
        arm.Ring(c,x,fore,.032f,.029f);
        arm.Apply();
    }
    void Trouser(int i,Vector3 ankle,Vector3 knee,Vector3 hip){
        var leg=legs[i];
        var up=(hip-knee).normalized;
        var low=(knee-ankle).normalized;
        var x=Vector3.Cross(low,up).normalized;
        if(x.sqrMagnitude<.01f)x=Vector3.ProjectOnPlane(hipsRig.right,up).normalized;
        var z=Vector3.Cross(x,up);
        var shin=Vector3.Cross(x,low);
        var cap=(z+shin).normalized;
        leg.Ring(Vector3.Lerp(ankle,knee,.57f),x,shin,.078f,.08f);
        leg.Ring(Vector3.Lerp(ankle,knee,.71f),x,shin,.088f,.092f,.09f);
        leg.Ring(Vector3.Lerp(ankle,knee,.8f),x,shin,.081f,.089f,.065f);
        leg.Ring(Vector3.Lerp(ankle,knee,.91f),x,shin,.074f,.077f,.04f);
        leg.Ring(knee+cap*.009f,x,cap,.073f,.083f);
        leg.Ring(Vector3.Lerp(knee,hip,.13f),x,z,.079f,.088f,.05f);
        leg.Ring(Vector3.Lerp(knee,hip,.2f),x,z,.089f,.091f,.07f);
        leg.Ring(Vector3.Lerp(knee,hip,.26f),x,z,.082f,.094f,.045f);
        leg.Ring(Vector3.Lerp(knee,hip,.55f),x,z,.097f,.108f,.025f);
        leg.Ring(Vector3.Lerp(knee,hip,.85f),x,z,.104f,.116f);
        leg.Ring(hip,x,z,.097f,.106f);
        leg.Apply();
    }
}
