#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;

// Local input harness for Field.unity only. No combat or save writes.
public partial class FieldMotion {
    [System.NonSerialized] public bool freeReview, driveTest;
    [System.NonSerialized] public bool alternateRoute,reverseInput,unseenRoute,switchback,zigzag;
    [System.NonSerialized] public int turnStudy;
    float turnVelocity;
    Vector3 reviewVelocity;
    float reviewYaw;
    public float topReached,returnZ=100;
    public bool heldHeading;
    // Called once on a fresh actor in the opt-in editor preview.
    public void PreviewLanding(bool toe,bool reversed,bool coast){
        edgeTrial=laneTrial=pivotTrial=guideTrial=sweepTrial=curveTrial=marginTrial=true;
        descentLimit=7.5f;
        landingTrial=toe||coast;
        plantTrial=rampTrial=coastTrial=coast;
        alternateRoute=true;
        reverseInput=reversed;
        BeginFreeReview(true);
    }
    public void BeginFreeReview(bool scripted){
        freeReview=true;
        driveTest=scripted;
        balanceTrial=true;
        previous=transform.position;
        reviewYaw=transform.eulerAngles.y;
        enemy.gameObject.SetActive(false);
        PrepareOnline();
    }
    void WalkReview(float dt){
        if(dt<=0)return;
        var k=Keyboard.current;
        Vector2 stick=Vector2.zero;
        bool sprint=false,hold=false;
        if(driveTest){
            float t=elapsed;
            if(zigzag){
                if(t<.92f)stick=Vector2.zero;
                else if(t<1.95f){stick=Vector2.up;sprint=true;}
                else if(t<2.23f){stick=Vector2.up+Vector2.left;sprint=true;}
                else if(t<2.67f){stick=Vector2.right;sprint=true;}
                else if(t<3.12f){stick=Vector2.left;sprint=true;}
                else if(t<3.43f){stick=Vector2.up+Vector2.right;sprint=true;}
                else if(t<4.98f){stick=Vector2.up;sprint=true;}
                else if(t<5.34f){stick=Vector2.right;hold=true;}
                else if(t<5.6f){stick=Vector2.left;hold=true;}
                else if(t<5.87f){stick=Vector2.zero;}
                else if(t<7.04f){stick=Vector2.down;sprint=true;}
                else if(t<7.42f){stick=Vector2.up;sprint=true;}
                else if(t<7.75f){stick=Vector2.down+Vector2.left;sprint=true;}
                else if(t<8.07f){stick=Vector2.right;sprint=true;}
                else if(t<10.45f){stick=Vector2.down;sprint=true;}
                else if(t<10.83f)stick=Vector2.zero;
                else if(t<11.56f){stick=Vector2.up+Vector2.left;hold=true;}
            }else if(switchback){
                if(t<.8f)stick=Vector2.zero;
                else if(t<2.24f){stick=Vector2.up;sprint=true;}
                else if(t<2.4f){stick=Vector2.right;sprint=true;}
                else if(t<2.72f){stick=Vector2.left;sprint=true;}
                else if(t<2.95f){stick=Vector2.right;sprint=true;}
                else if(t<4.70f){stick=Vector2.up;sprint=true;}
                else if(t<5.02f)stick=Vector2.zero;
                else if(t<5.46f){stick=Vector2.left;hold=true;}
                else if(t<5.82f){stick=Vector2.right;hold=true;}
                else if(t<7.01f){stick=Vector2.down;sprint=true;}
                else if(t<7.23f){stick=Vector2.up;sprint=true;}
                else if(t<9.59f){stick=Vector2.down;sprint=true;}
                else if(t<9.97f)stick=Vector2.zero;
                else if(t<10.41f){stick=Vector2.right;hold=true;}
                else if(t<11.25f)stick=Vector2.up;
            }else if(unseenRoute){
                if(t<.86f)stick=Vector2.zero;
                else if(t<1.31f)stick=Vector2.up+Vector2.left;
                else if(t<2.8f){stick=Vector2.up;sprint=true;}
                else if(t<3.19f)stick=Vector2.zero;
                else if(t<3.91f){stick=Vector2.up+Vector2.right;hold=true;}
                else if(t<4.5f){stick=Vector2.up;sprint=true;}
                else if(t<4.94f)stick=Vector2.zero;
                else if(t<5.75f){stick=Vector2.down;sprint=true;}
                else if(t<6.16f)stick=Vector2.zero;
                else if(t<6.64f)stick=Vector2.down+Vector2.right;
                else if(t<8.96f){stick=Vector2.down;sprint=true;}
                else if(t<9.4f)stick=Vector2.zero;
                else if(t<10.05f)stick=Vector2.up+Vector2.left;
                else if(t<10.86f)stick=Vector2.up;
            }else if(alternateRoute){
                if(t<1)stick=Vector2.zero;
                else if(t<2.63f){stick=Vector2.up;sprint=true;}
                else if(t<3.05f)stick=Vector2.zero;
                else if(t<3.64f)stick=Vector2.up+Vector2.right;
                else if(t<4.38f){stick=Vector2.up;sprint=true;}
                else if(t<4.86f)stick=Vector2.zero;
                else if(t<5.66f){stick=Vector2.down;sprint=true;}
                else if(t<6.03f)stick=Vector2.zero;
                else if(t<6.61f){stick=Vector2.down+Vector2.left;hold=true;}
                else if(t<8.78f){stick=Vector2.down;sprint=true;}
                else if(t<9.25f)stick=Vector2.zero;
                else if(t<9.94f)stick=Vector2.up+Vector2.left;
                else if(t<10.65f)stick=Vector2.up+Vector2.right;
            }else if(t<1)stick=Vector2.zero;
            else if(t<1.6f){stick=Vector2.right;hold=true;}
            else if(t<2.2f){stick=Vector2.left;hold=true;}
            else if(t<6){stick=Vector2.up;sprint=t>2.7f;}
            else if(t<6.5f)stick=Vector2.zero;
            else if(t<11){stick=Vector2.down;sprint=t>7;}
        }else if(k!=null){
            stick=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),
                              (k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
            sprint=k.leftShiftKey.isPressed;
            hold=k.spaceKey.isPressed;
        }
        if(reverseInput)stick.x=-stick.x;
        if(elapsed<.65f)stick=Vector2.zero;
        stick=Vector2.ClampMagnitude(stick,1);
        heldHeading|=hold&&stick.sqrMagnitude>.1f;
        Vector3 input=new Vector3(stick.x,0,stick.y);
        if(input.sqrMagnitude>.01f && !hold)reviewYaw=Atan2(input.x,input.z)*Rad2Deg;
        float yaw=MoveTowardsAngle(transform.eulerAngles.y,reviewYaw,(turnStudy==2?275:365)*dt);
        if(turnStudy==1){
            float delta=DeltaAngle(transform.eulerAngles.y,reviewYaw);
            float desiredSpin=Sign(delta)*Min(365,Sqrt(2*2800*Abs(delta)));
            turnVelocity=MoveTowards(turnVelocity,desiredSpin,2800*dt);
            if(Abs(delta)<=Abs(turnVelocity*dt)&&turnVelocity*delta>=0){yaw=reviewYaw;turnVelocity=0;}
            else yaw=transform.eulerAngles.y+turnVelocity*dt;
        }
        var wish=input*(hold?2.1f:sprint?4.6f:1.7f);
        reviewVelocity=Vector3.MoveTowards(reviewVelocity,wish,(input.sqrMagnitude>.01f?18:24)*dt);
        var next=previous+reviewVelocity*dt;
        next.x=Clamp(next.x,-1.1f,1.4f);
        next.z=Clamp(next.z,-3.25f,10.95f);
        if(Physics.Raycast(next+Vector3.up*3,Vector3.down,out var hit,5,1))
            next.y=SmoothDamp(previous.y,hit.point.y,ref vertical,.055f,Mathf.Infinity,dt);
        travel=(next-previous)/dt;
        previous=next;
        topReached=Max(topReached,next.z);
        if(topReached>10)returnZ=Min(returnZ,next.z);
        transform.SetPositionAndRotation(next,Quaternion.Euler(0,yaw,0));
        float target=Vector3.ProjectOnPlane(travel,Vector3.up).magnitude;
        tilt=Lerp(tilt,Clamp((target-speed)*4,-9,12),1-Exp(-12*dt));
        speed=Lerp(speed,target,1-Exp(-9*dt));
        int desired=target>3?4:target>.15f?1:Abs(DeltaAngle(yaw,reviewYaw))>10?5:0;
        if(mode!=desired){
            mode=desired;
            a.CrossFadeInFixedTime(Animator.StringToHash(mode==4?"Run":mode==1?"Walk":mode==5?"Turn":"Idle"),.1f);
        }
        phase=hold?"Passo lateral":Labels[mode];
        a.speed=mode==4?1.35f:mode==1?Clamp(target/1.6f,.75f,1.3f):1;
    }
}
#endif
