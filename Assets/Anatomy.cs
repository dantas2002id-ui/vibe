using UnityEngine;
using System.Collections.Generic;

public partial class Sanctuary {
    const int NeckSides=32, NeckRows=7;
    readonly Vector3[] jawLine=new Vector3[NeckSides], neckPoints=new Vector3[NeckRows*NeckSides];
    Transform throat;
    Mesh throatMesh;
    void MakeNeck(Transform parent){
        var uv=new List<Vector2>();
        var triangles=new List<int>();
        for(int j=0;j<NeckRows;j++)for(int i=0;i<NeckSides;i++){
            float a=2*Mathf.PI*i/NeckSides;
            uv.Add(new Vector2(Mathf.Cos(a),j/(NeckRows-1f)));
            if(j==0)continue;
            int a0=(j-1)*NeckSides+i,b0=(j-1)*NeckSides+(i+1)%NeckSides;
            triangles.AddRange(new[]{a0,b0,a0+NeckSides,b0,b0+NeckSides,a0+NeckSides});
        }
        Paint("eeaa78").SetFloat("_Finish",9);
        throat=Surface(parent,"Pescoço",Vector3.zero,"eeaa78",new List<Vector3>(neckPoints),uv,triangles);
        throatMesh=throat.GetComponent<MeshFilter>().sharedMesh;
        throatMesh.MarkDynamic();
        FitNeck();
        // Fold the linen along the actual chest profile, following the open V.
        foreach(int side in new[]{-1,1}){
            var panel=new List<Vector3>();var tex=new List<Vector2>();var faces=new List<int>();
            for(int j=5;j<=9;j++){
                int center=j*(NeckSides+1)+(side<0?NeckSides:0);
                float h=(restRibs[center].y-1.24f)/.161f;
                for(int k=0;k<3;k++){
                    float u=h*2.12f+.82f*k*(.18f+.82f*h);
                    int col=(int)u;
                    var p=Vector3.Lerp(restRibs[center+side*col],restRibs[center+side*(col+1)],u-col);
                    panel.Add(p+V(side*.004f*k,h*h*.015f,k==1?.016f:.005f));
                    tex.Add(new Vector2(k*.043f,h*.19f));
                    int n=panel.Count-1;
                    if(j>5&&k>0)faces.AddRange(new[]{n-4,n-3,n-1,n-3,n,n-1});
                }
            }
            if(side<0)faces.Reverse();
            Surface(parent,"Gola de linho",Vector3.zero,Linen,panel,tex,faces);
        }
    }
    void FitNeck(){
        // Pin both boundaries in body space. Only interior rings interpolate.
        var q=neck.localRotation;
        var head=q*skull.localRotation;
        var baseOfSkull=neck.localPosition+q*skull.localPosition;
        for(int i=0;i<NeckSides;i++){
            Vector3 start=ribs[ribs.Length-NeckSides-1+i];
            Vector3 end=baseOfSkull+head*Vector3.Scale(jawLine[i],skull.localScale);
            float a=2*Mathf.PI*i/NeckSides,x=Mathf.Sin(a),z=Mathf.Cos(a);
            var middle=neck.localPosition+q*V((natural?.059f:.071f)*x,.075f,.006f+(natural?.057f:.069f)*z);
            var upper=baseOfSkull+head*Vector3.Scale(V(.067f*x,-.023f,.006f+.065f*z),skull.localScale);
            for(int j=0;j<NeckRows;j++){
                float t=j/(NeckRows-1f),s=1-t;
                neckPoints[j*NeckSides+i]=s*s*s*start+3*s*t*(s*middle+t*upper)+t*t*t*end;
            }
        }
        throatMesh.vertices=neckPoints;throatMesh.RecalculateNormals();throatMesh.RecalculateBounds();
    }
}
