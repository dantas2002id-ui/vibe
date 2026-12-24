using UnityEngine;
using System.Collections.Generic;

public partial class Sanctuary
{
    readonly List<Transform> fires=new();
    void Chapel(GroveBatch b,float angle){
        Vector3 along=Dir(angle),rightward=Dir(angle+90);
        Vector3 At(float x,float y,float z)=>rightward*x+Vector3.up*y+along*z;
        string[] stone={"656377","5d626e","777582","4a5361"};
        for(int s=-1;s<=1;s+=2){
            Vector3 p=along*8.78f;
            // Broken wings of the nave, offset joints and stepped buttresses.
            for(int j=0;j<7;j++){
                int height=j<2?11:Mathf.RoundToInt(8-j*.68f+R(-1,1));
                for(int k=0;k<height;k++){
                    float x=1.72f+j*.69f+(k%2)*.21f;
                    b.Block(At(s*x,.146f+.297f*k,0),V(.679f,.287f,.61f),stone[Random.Range(0,4)],angle,0,.72f);
                }
            }
            for(int k=0;k<11;k++){
                b.Block(At(1.62f*s,.16f+k*.293f,-.46f),V(.68f,.286f,.77f),stone[k%4],angle,0,.72f);
                b.Block(At(1.53f*s,.16f+k*.293f,-.886f),V(.274f,.29f,.23f),"827b80",angle,0,.72f);
            }
            for(int k=0;k<3;k++){
                b.Block(At(1.62f*s,2.94f+k*.12f,-.49f),V(.86f+.13f*k,.109f,1.16f),"817887",angle,0,.72f);
            }
            for(int k=0;k<10;k++){
                float t=(k+.5f)/10;
                float x=1.59f*(1-t*t),y=3.24f+1.98f*t;
                b.Block(At(x*s,y,-.54f),V(.82f,.195f+.183f*t*t,.77f),stone[(k+2)%4],angle+90,-s*Mathf.Atan(1.61f*t)*Mathf.Rad2Deg,.72f);
                b.Block(At(x*s,y,-1.003f),V(.12f,.202f+.18f*t*t,.172f),"97909a",angle+90,-s*Mathf.Atan(1.61f*t)*Mathf.Rad2Deg,.72f);
            }
            // Split burgundy banner, faded gold thread.
            for(int k=0;k<9;k++){
                float h=1.49f-.062f*Mathf.Abs(k-4)-R(0,.12f);
                b.Block(At(s*(2.37f+.096f*k),2.82f-h*.5f,-.454f),V(.098f,h,.07f),k==0||k==8?"bd9259":"9a2533",angle);
            }
            b.Block(At(s*2.75f,2.84f,-.45f),V(1.17f,.067f,.09f),"a67744",angle);
            b.Block(At(s*2.75f,2.22f,-.51f),V(.06f,.86f,.045f),"f7bc61",angle);
            b.Block(At(s*2.75f,2.32f,-.51f),V(.47f,.056f,.049f),"f7bc61",angle);
            Place(b,p,true);
            var torch=along*7.63f+rightward*(s*1.68f);
            b.Block(V(0,.68f,0),V(.139f,1.36f,.139f),"402b2e",angle);
            for(int k=0;k<4;k++){
                float w=.21f+.078f*k;
                b.Block(V(0,1.18f+.088f*k,0),V(w,.083f,w),k==3?"a17a47":"292334",angle);
            }
            Place(b,torch,true);
            for(int k=0;k<7;k++){
                var t=Box(terrain,torch+Dir(k*60)*.098f+Vector3.up*1.57f,V(.113f,.4f,.113f),k%3==0?"+fff2ac":k%3==1?"+ffaf3e":"+ff5d21",angle+k*27);
                fires.Add(t);scenery.Add(t);
            }
            for(int i=0;i<5;i++){
                Vector3 grave=Dir(angle+s*(31+i*9+R(-3,3)))*R(7.85f,8.95f);
                float h=R(.7f,1.53f);
                b.Block(V(0,h*.5f,0),V(.205f,h,.21f),"777686",angle,0,.72f);
                b.Block(V(0,h*.74f,0),V(.76f,.173f,.19f),"83818a",angle,0,.72f);
                b.Block(V(0,.24f,0),V(.57f,.51f,.39f),"51586a",angle,0,.72f);
                Place(b,grave,true);
            }
        }
    }
    void Flicker(){
        for(int i=0;i<fires.Count;i++){
            float h=.29f+.18f*Mathf.Sin(Time.time*10+i*13.2f)+.14f*Mathf.Sin(Time.time*17+i);
            var t=fires[i];
            t.localScale=V(.116f,.17f+h,.115f);
            var p=t.localPosition;p.y=1.55f+h*.44f;t.localPosition=p;
        }
    }
}
