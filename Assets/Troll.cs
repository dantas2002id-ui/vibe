using UnityEngine;

public partial class Sanctuary {
    TrollSkin troll;
    Transform trollRoot,trollHead;
    Renderer[] knightPlates;
    const string Hide="889565",Brow="576347",Ivory="dfc796";
    void MakeTroll(Transform t){
        // Cache the soldier before attaching the skin or shared sword.
        knightPlates=t.GetComponentsInChildren<Renderer>(true);
        trollRoot=Node(t,"Troll da mata",Vector3.zero);
        troll=new TrollSkin(this,trollRoot);
        Paint(Hide).SetFloat("_Finish",17);
        trollHead=Node(trollRoot,"Rosto",Vector3.zero);
        var h=trollHead;
        for(int i=-1;i<=1;i+=2){
            // Cartilage flares away from the temples and ends in a swept point.
            Forge(h,V(i*.119f,.006f,-.008f),.042f,.048f,"829160",-.023f,.67f,.04f,1,.102f,.62f,.179f,0).localRotation=Quaternion.Euler(-19,0,-i*62);
            Forge(h,V(i*.153f,.022f,.019f),.018f,.023f,"74553c",0,1,.083f,0).localRotation=Quaternion.Euler(-19,0,-i*62);
            Forge(h,V(i*.071f,.014f,.127f),.053f,.036f,"302823",-.035f,0,-.008f,1,.027f,.87f,.04f,0);
            Forge(h,V(i*.071f,.014f,.158f),.023f,.014f,"+ffaf32",-.012f,0,0,1,.012f,0);
            Forge(h,V(i*.072f,.041f,.135f),.075f,.047f,Brow,-.019f,.79f,.009f,1,.044f,.52f,.05f,0).localRotation=Quaternion.Euler(0,i*21,i*17);
            Forge(h,V(i*.083f,-.109f,.182f),.025f,.024f,Ivory,-.029f,.7f,0,1,.048f,.68f,.092f,0).localRotation=Quaternion.Euler(-14,0,-i*13);
            Forge(h,V(i*.027f,-.034f,.222f),.014f,.01f,"392c21",-.008f,.6f,0,1,.008f,.5f);
        }
        Forge(h,V(0,-.018f,.161f),.057f,.067f,"758255",-.038f,.4f,-.022f,1,.011f,.8f,.086f,.28f);
        Forge(h,V(0,-.082f,.175f),.112f,.032f,"392b25",-.012f,.68f,0,1,.013f,.66f);
        Forge(h,V(0,-.105f,.166f),.096f,.044f,"697148",-.031f,.45f,.001f,1,.019f,.84f);
    }
    bool CheckTroll(){
        common=false;
        int disconnected=0,samples=0;
        float closest=10;
        float handGap=10;
        var timer=System.Diagnostics.Stopwatch.StartNew();
        foreach(var move in new[]{Move.Idle,Move.Heavy,Move.Thrust,Move.Rush,Move.Flurry,Move.Punish,Move.Block,Move.Stun}){
            ResetFight();
            guard.StartMove(move);
            for(int j=0;j<12;j++){
                float u=j/11f;
                if(move==Move.Idle){guard.step=u*2*Mathf.PI;guard.velocity=guard.root.forward*2.12f;}
                guard.age=u*(guard.attacking?Stats(guard).wind+Stats(guard).active+.1f:1.1f);
                if(move==Move.Rush)guard.pos=right*(2.65f-RushDistance(guard.age));
                Pose(guard);
                TrollPose();
                if(!troll.Connected())disconnected++;
                samples++;
                for(int i=0;i<2;i++){
                    var e=guard.lower[i].localPosition;
                    closest=Mathf.Min(closest,Mathf.Sqrt(e.x*e.x+e.z*e.z));
                }
            }
        }
        foreach(var move in new[]{Move.Heavy,Move.Thrust,Move.Rush,Move.Flurry}){
            ResetFight();hero.pos=-right*.62f;guard.pos=right*.62f;
            guard.StartMove(move);
            var strike=Stats(guard);
            for(int j=0;j<=48;j++){
                guard.age=(strike.wind+strike.active)*j/48;
                Pose(guard);
                foreach(var hand in guard.gloves){
                    Vector3 delta=hand.position-hero.pos;
                    delta.y=0;
                    handGap=Mathf.Min(handGap,delta.magnitude);
                }
            }
        }
        Debug.Log($"TROLL handAxisGap={handGap:F3}");
        Debug.Log($"TROLL samples={samples} detached={disconnected} elbowRadius={closest:F3} checkMs={timer.ElapsedMilliseconds}");
        ResetFight();
        return disconnected==0&&handGap>.34f;
    }
    void TrollPose(){
        var f=guard;
        var q=helmRig.localRotation;
        Vector3 head=helmRig.localPosition+q*V(0,1.557f,.096f);
        trollHead.localPosition=head;
        trollHead.localRotation=q;
        var skin=troll;
        skin.Begin();
        var hip=Vector3.up*.84f;
        var spine=V(0,1.25f,-.041f);
        skin.Sweep(hip,V(0,1.155f,0),.181f,.197f,.06f,1,0);
        skin.Sweep(V(0,1.075f,.013f),spine,.178f,.223f,.079f);
        skin.Sweep(spine,V(0,1.379f,-.068f),.206f,.162f,.08f);
        skin.Sweep(spine,head,.178f,.124f,.068f);
        skin.Sweep(head-q*V(0,.034f,0),head+q*V(0,.056f,-.025f),.151f,.157f,.037f);
        skin.Sweep(head+q*V(0,-.084f,.081f),head+q*V(0,-.126f,.083f),.128f,.104f,.022f);
        for(int i=0;i<2;i++){
            float s=i*2-1;
            var shoulder=guardShoulders[i];
            var elbow=f.lower[i].localPosition;
            var grip=f.gloves[i].localPosition;
            var thigh=f.thighs[i];
            var knee=thigh.localPosition;
            var socket=hip+armorHip.localRotation*V(s*.124f,0,0);
            var foot=f.feet[i];
            Vector3 Sole(float x,float y,float z)=>foot.localPosition+foot.localRotation*V(x,y,z);
            var ankle=Sole(0,-.137f,0);
            skin.Sweep(V(s*.072f,1.36f,-.047f),shoulder,.143f,.133f,.067f);
            skin.Sweep(V(s*.091f,1.217f,.139f),shoulder+V(-s*.114f,-.017f,.074f),.096f,.082f,.026f);
            skin.Sweep(V(s*.086f,1.284f,-.159f),shoulder+V(-s*.107f,.033f,-.149f),.09f,.101f,.03f);
            skin.Sweep(V(s*.048f,1.094f,.155f),V(s*.056f,1.025f,.147f),.057f,.05f,.027f);
            var biceps=Vector3.Lerp(shoulder,elbow,.44f);
            skin.Sweep(shoulder,biceps,.117f,.099f,.04f);
            skin.Sweep(biceps,elbow,.094f,.068f,.021f);
            var flexor=Vector3.Lerp(elbow,grip,.31f);
            skin.Sweep(elbow,flexor,.065f,.082f,.023f);
            skin.Sweep(flexor,Vector3.Lerp(elbow,grip,.91f),.082f,.055f,.023f);
            var hand=f.gloves[i].localRotation;
            skin.Sweep(grip-hand*Vector3.forward*.039f,grip+hand*Vector3.forward*.035f,.078f,.086f,.02f);
            skin.Sweep(grip+hand*V(-s*.065f,0,.032f),grip+hand*V(-s*.049f,.063f,.006f),.044f,.038f,.015f);
            for(int k=-1;k<=1;k++){
                var knuckle=grip+hand*V(k*.043f,.026f,.064f);
                skin.Sweep(knuckle,knuckle+hand*V(0,-.041f,0),.032f,.026f,.011f);
            }
            skin.Sweep(hip+V(0,.015f,0),socket,.18f,.131f,.046f,1,1);
            Vector3 quad=Vector3.Lerp(socket,knee,.39f);
            skin.Sweep(socket,quad,.13f,.114f,.032f,1,.85f);
            skin.Sweep(quad,knee,.114f,.074f,.024f,.85f,0);
            var calf=Vector3.Lerp(knee,ankle,.34f);
            skin.Sweep(knee,calf,.075f,.086f,.022f);
            skin.Sweep(calf,ankle,.085f,.052f,.019f);
            skin.Sweep(ankle,Sole(0,-.179f,-.029f),.055f,.064f,.016f);
            skin.Sweep(Sole(0,-.18f,-.031f),Sole(0,-.191f,.119f),.063f,.052f,.019f);
            for(int j=-1;j<=1;j++){
                skin.Sweep(Sole(j*.047f,-.182f,.067f),Sole(j*.048f,-.209f,.159f-.02f*s*j),.044f,.034f,.012f);
            }
        }
        skin.Finish();
    }
}
