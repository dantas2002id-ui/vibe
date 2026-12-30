using UnityEngine;

public partial class Sanctuary {
    Vector3 Shoulder(Fighter f,float side)=>f==hero?clavicles[side>0?1:0].localPosition:guardShoulders[side>0?1:0];
    static bool TwoHands(Fighter f)=>!IsSpell(f.move)&&f.move!=Move.Roll&&f.move!=Move.Stun&&f.hp>0;
    // Solve the reachable region of the rigid handle, preserving both grip offsets.
    void FitGrip(Fighter f){
        var axis=f.arm.localRotation*Vector3.forward;
        var pivot=f.arm.localPosition+axis*.2665f;
        bool paired=TwoHands(f);
        // At close range carry the resting blade outside the opponent's shoulder.
        if(!common&&!onTrail&&(f.move==Move.Idle||f.move==Move.Hurt||f.move==Move.Stun)){
            float dist=Vector3.Distance(hero.pos,guard.pos);
            float close=Ease((3.1f-dist)/1.12f);
            float side=f==hero?-1:1;
            var outside=Quaternion.Inverse(f.body.localRotation)*Quaternion.Euler(-19,side*78,0);
            f.arm.localRotation=Quaternion.Slerp(f.arm.localRotation,outside,close);
            axis=f.arm.localRotation*Vector3.forward;
        }
        for(int k=0;k<(paired?5:1);k++){
            float sign=k%2==0?1:-1;
            var center=Shoulder(f,sign)-axis*(sign*.0985f);
            pivot=center+Vector3.ClampMagnitude(pivot-center,.664f);
        }
        f.arm.localPosition=pivot-axis*.2665f;
    }
    void SwordStrike(Fighter f,ref float yaw,ref float pitch,ref float height,ref float transfer,
                     ref float stride,ref Vector3 hand,ref Quaternion sword){
        var a=Stats(f);
        float t=f.age-a.wind;
        bool stab=f.move==Move.Thrust;
        bool rush=f.move==Move.Rush;
        bool rapid=f.move==Move.Flurry;
        bool heavy=f.move==Move.Heavy;
        bool vertical=Finisher(f)||rapid&&pulse==3;
        bool reverse=f.move==Move.Light&&combo==2||rapid&&pulse%2==1;
        float side=reverse?-1:1;
        float pre=rapid?.085f:heavy?.185f:vertical?.145f:.108f;
        float after=rapid?.093f:heavy?.195f:.132f;
        float wind=Ease(f.age/Mathf.Max(.042f,a.wind-pre*.82f));
        float recovery=Ease((t-after)/Mathf.Max(.04f,a.active+a.recovery-after));
        if(rapid&&pulse<3)recovery=0;
        float weight=wind*(1-recovery);
        // Hips lead the hands, then the edge passes through the line of aim at contact.
        float drive=Ease((t+pre+.048f)/(pre+after));
        float arc=t<0?Mathf.Pow(Mathf.Clamp01(1+t/pre),1.65f):1+1-Mathf.Pow(1-Mathf.Clamp01(t/after),1.7f);
        float start=1-Mathf.Min(1,arc),end=Mathf.Max(0,arc-1);
        float lunge=Mathf.Sin(Mathf.PI*drive);
        float turn=side*Mathf.Lerp(heavy?49:36,-34,drive);
        float tilt=Mathf.Lerp(-7,16,drive);
        float azimuth=side*(start*(heavy?104:81)-end*76);
        float elevation=reverse?start*21-end*34:-start*(rapid?14:47)+end*23;
        float edge=reverse?26:rapid?-12:-34;
        Vector3 grip=V(side*(.24f-.41f*drive),Mathf.Lerp(reverse?.85f:1.34f,reverse?1.39f:.91f,drive),.28f+.21f*lunge);
        if(vertical){
            turn=Mathf.Lerp(17,-13,drive);
            tilt=Mathf.Lerp(-10,22,drive);
            azimuth=10*start-9*end;
            elevation=-108*start+30*end;
            edge=-84;
            grip=V(.055f,Mathf.Lerp(1.64f,.89f,drive),.31f+.19f*lunge);
        }
        if(stab){
            turn=Mathf.Lerp(37,-13,drive);
            tilt=Mathf.Lerp(1,19,drive);
            grip=V(.19f*(1-drive),1.12f+.085f*drive,.19f+.37f*drive);
            azimuth=-8*start;
            elevation=-6*start;
            edge=-45;
        }
        if(rush){
            float run=Ease((f.age-.17f)/.18f)*(1-Ease((f.age-.60f)/.17f));
            grip.y-=.38f*run;
            elevation+=53*run;
        }
        float contactWeight=1-start-end;
        elevation+=contactWeight*(f==hero?-11:common?0:6);
        grip.y+=contactWeight*(f==hero?.105f:.035f);
        yaw=Mathf.Lerp(yaw,turn,weight);
        pitch=Mathf.Lerp(pitch,tilt,weight);
        height-=weight*(.045f+.075f*drive+.035f*lunge);
        transfer=weight*Mathf.Lerp(-.075f,heavy||vertical||stab?.19f:.11f,drive);
        if(rush){
            float load=Ease(f.age/.27f)*(1-Ease((f.age-.27f)/.15f));
            float burst=Ease((f.age-.27f)/.16f)*(1-Ease((f.age-.58f)/.19f));
            float catchStep=Ease((f.age-.57f)/.155f)*(1-Ease((f.age-.725f)/.32f));
            height+=-.145f*load+.072f*burst-.074f*catchStep;
            pitch+=13*load+23*burst+6*catchStep;
            transfer+=-.067f*load+.134f*burst+.048f*catchStep;
            stride=.62f*load-.72f*burst-.35f*catchStep;
        }
        var torso=Quaternion.Euler(pitch-16*f.recoil,yaw,3*stride+6*f.recoil);
        var local=Quaternion.Inverse(torso)*Quaternion.Euler(elevation,azimuth,edge);
        var center=Vector3.Lerp(hand+sword*V(0,0,.2665f),grip,weight);
        sword=Quaternion.Slerp(sword,local,weight);
        hand=center-sword*V(0,0,.2665f);
    }
}
