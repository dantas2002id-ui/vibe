#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Offline foothold experiment for the scripted FieldLab route only.
public partial class FieldMotion {
    struct StepTarget {
        public Vector3 p;
        public Quaternion q;
        public float at,begin,climb;
    }
    List<StepTarget>[] plan;
    static StepTarget Anchor(Vector3 center,float yaw,int side,float at,bool snap=true){
        var heading=Quaternion.Euler(0,yaw,0);
        Vector3 forward=heading*Vector3.forward;
        Vector3 p=center+heading*new Vector3(side==0?-.132f:.132f,0,-.052f);
        if(snap && p.z>6 && p.z<8){
            p.z=6.2f+Floor((p.z-6)/.4f)*.4f-forward.z*.068f;
        }
        if(!snap){
            float best=float.PositiveInfinity;
            Vector3 selected=p;
            for(int k=-10;k<=10;k++){
                Vector3 trial=p+forward*(k*.02f);
                if(!Physics.Raycast(trial+Vector3.up*3,Vector3.down,out var floor,5,1))continue;
                float score=Abs(k)*.02f;
                if(score>=best)continue;
                var along=Vector3.ProjectOnPlane(forward,floor.normal).normalized;
                foreach(float extent in new[]{-.09f,.073f,.23f}){
                    var end=floor.point+along*extent;
                    if(!Physics.Raycast(end+Vector3.up*.4f,Vector3.down,out var surface,.8f,1)){score+=1;continue;}
                    float variation=Abs(surface.point.y-end.y);
                    if(variation>.082f)score+=variation*4;
                }
                if(score<best){selected=trial;best=score;}
            }
            p=selected;
        }
        if(!Physics.Raycast(p+Vector3.up*3,Vector3.down,out var h,5,1))throw new System.Exception("Missing foothold");
        var q=Quaternion.LookRotation(Vector3.ProjectOnPlane(forward,h.normal),h.normal);
        var ankle=h.point+h.normal*.099f;
        float up=0;
        for(int n=0;n<=8;n++)for(int s=-1;s<=1;s+=2){
            var sole=ankle+q*new Vector3(s*.048f,-.0985f,-.078f+n*.036f);
            if(Physics.Raycast(sole+Vector3.up*.4f,Vector3.down,out var ground,.8f,1))
                up=Max(up,ground.point.y-sole.y);
        }
        return new StepTarget{p=ankle+Vector3.up*up,q=q,at=at};
    }
    public void PreparePlan(){
        plan=new[]{new List<StepTarget>(),new List<StepTarget>()};
        for(int j=0;j<2;j++)plan[j].Add(Anchor(Vector3.zero,0,j,0));
        Vector3 previous=Vector3.zero;
        float lastYaw=0,dist=0,lastTime=0;
        int side=0;
        float lastLanding=0;
        var culture=System.Globalization.CultureInfo.InvariantCulture;
        foreach(var line in System.IO.File.ReadLines("Docs/TechnicalResearch/ComparativeResults/FieldSlip.csv")){
            var r=line.Split(',');
            if(r[3]!="SoleLeft")continue;
            float t=float.Parse(r[0],culture);
            var center=new Vector3(float.Parse(r[11],culture),0,float.Parse(r[12],culture));
            float yaw=t<9?0:t<10?180*SmoothStep(0,1,t-9):t<13.8f?180:t<15?180+180*SmoothStep(0,1,(t-13.8f)/1.2f):360;
            float delta=Vector3.Distance(center,previous)+Abs(yaw-lastYaw)*.004f;
            dist+=delta;
            previous=center;lastYaw=yaw;
            if(dist<Clamp(delta*60*.205f,.32f,.63f)||t-lastTime<.15f)continue;
            float spacing=Clamp(t-lastTime,.15f,.38f);
            dist=0;lastTime=t;
            var step=Anchor(center,yaw,side,t-spacing*.45f);
            step.begin=Max(lastLanding,step.at-spacing);
            if(step.at<step.begin+.11f)step.at=step.begin+.11f;
            lastLanding=step.at;
            plan[side].Add(step);
            side=1-side;
        }
        for(int n=0;n<2;n++){
            var step=Anchor(Vector3.zero,360,side,lastLanding+.22f);
            step.begin=lastLanding;lastLanding=step.at;
            plan[side].Add(step);side=1-side;
        }
    }
    [System.NonSerialized] public bool reviewFeet,interpolateReview;
    public bool balanceTrial;
    public Vector2 sway;
    Vector2 swayVelocity;
    Vector4[] route;
    string[] phases;
    public void LoadDuelRoute(bool mirror=false){
        var lines=System.IO.File.ReadAllLines("Docs/TechnicalResearch/ComparativeResults/ControllerRoute.csv");
        route=new Vector4[lines.Length-1];phases=new string[route.Length];
        for(int i=0;i<route.Length;i++){
            var data=lines[i+1].Split(',');
            float Value(int k)=>float.Parse(data[k],System.Globalization.CultureInfo.InvariantCulture);
            float sign=mirror?-1:1; route[i]=new Vector4(sign*Value(2),Value(3),sign*Value(4),Value(5));phases[i]=data[1];
        }
        movingSide=mirror?1:0; previous=transform.position=new Vector3(route[0].x,0,route[0].y);
    }
    void DuelRoute(float dt){
        int n=Clamp(RoundToInt(elapsed*120),0,route.Length-1);
        var r=route[n];
        if(interpolateReview){
            float sample=Clamp(elapsed*120,0,route.Length-1);
            int lo=FloorToInt(sample),hi=Min(lo+1,route.Length-1);
            float blend=sample-lo;
            r.x=Lerp(route[lo].x,route[hi].x,blend);
            r.y=Lerp(route[lo].y,route[hi].y,blend);
            r.z=LerpAngle(route[lo].z,route[hi].z,blend);
        }
        phase=phases[n];
        Vector3 dest=new Vector3(r.x,0,r.y);
        travel=(dest-previous)/Max(dt,.001f);previous=dest;
        float target=travel.magnitude;
        speed=Lerp(speed,target,1-Exp(-9*dt));
        float facing=balanceTrial?MoveTowardsAngle(transform.eulerAngles.y,r.z,365*dt):r.z;
        if(balanceTrial)facing=r.z+Clamp(DeltaAngle(r.z,facing),-42,42);
        transform.SetPositionAndRotation(dest,Quaternion.Euler(0,facing,0));
        int desired=r.w>.05f?15:phase=="pivot"||phase=="face"?5:target>3?4:target>.2f?1:0;
        if(mode!=desired){
            mode=desired;
            a.CrossFadeInFixedTime(Animator.StringToHash(mode==4?"Run":mode==1?"Walk":mode==5?"Turn":"Idle"),.1f);
        }
        a.speed=mode==4?1.35f:1;
        recoil=Clamp01(r.w/7);
        if(balanceTrial){
            // Closed-form critically damped response to each discrete impulse.
            int oldTick=Clamp(RoundToInt((elapsed-dt)*120),0,n);
            for(int k=oldTick+1;k<=n;k++){
                if(route[k].w<=route[k-1].w+.1f)continue;
                Vector2 dir=new Vector2(route[k].x-route[k-1].x,route[k].y-route[k-1].y).normalized;
                swayVelocity-=dir*(route[k].w*.39f);
            }
            float omega=13;
            var b=swayVelocity+omega*sway;
            float attenuation=Exp(-omega*dt);
            sway=(sway+b*dt)*attenuation;
            swayVelocity=(swayVelocity-omega*b*dt)*attenuation;
            recoil=0;
        }
        tilt=Lerp(tilt,Clamp((target-speed)*4,-9,12),1-Exp(-12*dt));
        enemy.gameObject.SetActive(false);
    }
    [System.NonSerialized] public float descentLimit;
    [System.NonSerialized] public bool settleTrial,arcTrial,edgeTrial;
    public int edgeRays,edgeAttempts,edgeChanges;
    [System.NonSerialized] public bool pivotTrial,guideTrial,sweepTrial,curveTrial,marginTrial;
    [System.NonSerialized] public bool laneTrial,blendTrial,landingTrial;
    [System.NonSerialized] public bool windowTrial,plantTrial,rampTrial,coastTrial,fixedTrial,featherTrial;
    [System.NonSerialized] public bool targetTrial,softTrial,quietTrial;
    // Unit distance with matched acceleration and braking ramps.
    static float RampProgress(float t){
        t=Clamp01(t);
        const float ramp=.14f;
        float edge=Min(t,1-t);
        float progress=(edge<ramp?edge*edge/(2*ramp):edge-.5f*ramp)/(1-ramp);
        return t<.5f?progress:1-progress;
    }
    [System.NonSerialized] public int corridorStudy;
    Vector3 LeaveRoom(int side,Vector3 point,float weight){
        var basis=pivotTrial?Quaternion.Euler(0,reviewYaw,0):transform.rotation;
        if(guideTrial){
            // Aim the next landing only as far as the body can rotate by then.
            float turnWeight=windowTrial?InverseLerp(.72f,1,weight):weight;
            float forwardTime=blendTrial?Lerp(.025f,.09f,SmoothStep(0,1,turnWeight)):weight>=1?.09f:.025f;
            if(quietTrial)forwardTime=Lerp(.025f,.09f,SmoothStep(0,1,InverseLerp(.93f,1,weight)));
            if(featherTrial)forwardTime=Lerp(.025f,.09f,SmoothStep(0,1,InverseLerp(.93f,1,weight)));
            float heading=MoveTowardsAngle(transform.eulerAngles.y,reviewYaw,365*forwardTime);
            basis=Quaternion.Euler(0,heading,0);
        }
        Vector3 across=basis*Vector3.right*(side==0?-1:1);
        Vector3 difference=point-plan[1-side][1].p;
        float fore=Abs(Vector3.Dot(difference,basis*Vector3.forward));
        float close=1-SmoothStep(0,1,InverseLerp(.28f,.47f,fore));
        float need=Clamp((pivotTrial?.255f:.235f)-Vector3.Dot(difference,across),0,.185f);
        var correction=across*(need*close*weight);
        if(guideTrial){
            var run=Vector3.ProjectOnPlane(travel,Vector3.up);
            if(run.magnitude>2.5f){
                var dir=run.normalized;
                correction-=dir*Min(0,Vector3.Dot(dir,correction));
            }
        }
        point+=correction;
        if((corridorStudy==3||corridorStudy==4)&&weight>=.999f)point=SeparateLanding(side,point,basis,.29f);
        return point;
    }
    Vector3 SeparateBoot(int side,Vector3 p,Quaternion q,float margin){
        var support=plan[1-side][1];
        Vector3 a=Vector3.ProjectOnPlane(q*Vector3.forward,Vector3.up).normalized;
        Vector3 b=Vector3.ProjectOnPlane(support.q*Vector3.forward,Vector3.up).normalized;
        Vector3 d=p-support.p+(a-b)*.065f;
        if(d.sqrMagnitude>.27f)return p;
        Vector3 ar=Vector3.Cross(Vector3.up,a),br=Vector3.Cross(Vector3.up,b);
        float smallest=1;
        Vector3 push=Vector3.zero;
        void Consider(Vector3 axis){
            float along=Vector3.Dot(d,axis);
            float need=.078f*(Abs(Vector3.Dot(axis,ar))+Abs(Vector3.Dot(axis,br)))
                       +.17f*(Abs(Vector3.Dot(axis,a))+Abs(Vector3.Dot(axis,b)))+margin-Abs(along);
            if(need<smallest){smallest=need;push=axis*Sign(along);}
        }
        Consider(ar);Consider(br);Consider(a);Consider(b);
        return p+push*Clamp(smallest,0,.135f);
    }
    readonly Vector3[] frameFoot=new Vector3[2];
    readonly Quaternion[] frameFacing={Quaternion.identity,Quaternion.identity};
    readonly Quaternion[] solvedFacing={Quaternion.identity,Quaternion.identity};
    Vector3 PassSupport(int j,Vector3 p,Quaternion q){
        Vector3 origin=previousPoint[j];
        Vector3 motion=p-origin;
        Vector3 path=Vector3.ProjectOnPlane(motion,Vector3.up);
        if(path.sqrMagnitude<.0001f)return p;
        var support=plan[1-j][1];
        if(corridorStudy>=9&&seenPoint[1-j]){
            support.p=frameFoot[1-j];support.q=frameFacing[1-j];
        }
        if(corridorStudy>=13&&j==1){
            // Resolve the second path in a frame moving with the first foot.
            var shiftSupport=previousPoint[0]-frameFoot[0];
            path-=Vector3.ProjectOnPlane(shiftSupport,Vector3.up);
            if(path.sqrMagnitude<.0001f)return p;
        }
        var center=support.p+(support.q*Vector3.forward-q*Vector3.forward)*.065f;
        var r=Vector3.ProjectOnPlane(origin-center,Vector3.up);
        float fraction=Clamp01(-Vector3.Dot(r,path)/path.sqrMagnitude);
        if(fraction<=0)return p;
        var closest=r+path*fraction;
        if(closest.sqrMagnitude>.16f)return p;
        Vector3 normal=Vector3.Cross(Vector3.up,path.normalized);
        if(Vector3.Dot(normal,closest)<0)normal=-normal;
        float Extent(Quaternion rot)=>.078f*Abs(Vector3.Dot(normal,rot*Vector3.right))+.17f*Abs(Vector3.Dot(normal,rot*Vector3.forward));
        float width=Extent(q)+Extent(support.q)+.028f;
        float shift=Clamp((width-closest.magnitude)/Max(.45f,fraction),0,.12f);
        if(corridorStudy>=10){
            float coast=SmoothStep(0,1,InverseLerp(0,.14f,path.magnitude));
            shift*=Lerp(.2f,1,coast);
        }
        if(corridorStudy>=12){
            // At a support exchange both feet can move before the planned contact.
            float longStep=SmoothStep(0,1,InverseLerp(.18f,.38f,path.magnitude));
            shift=Max(shift,longStep*Clamp((width+(corridorStudy>=16?.065f:.048f)-closest.magnitude)/Max(.4f,fraction),0,.21f));
        }
        Vector3 result=p+normal*shift;
        return corridorStudy>=8?Vector3.MoveTowards(origin,result,14.5f*Time.deltaTime):result;
    }
    Vector3 SeparateLanding(int side,Vector3 p,Quaternion q,float spacing){
        var support=plan[1-side][1];
        var d=Vector3.ProjectOnPlane(p-support.p+(q*Vector3.forward-support.q*Vector3.forward)*.065f,Vector3.up);
        if(d.sqrMagnitude>=spacing*spacing)return p;
        var outward=(q*Vector3.right)*(side==0?-1:1);
        var dir=d.magnitude>.035f?d.normalized:outward;
        return p+dir*(spacing-d.magnitude);
    }
    bool FitsEdge(Vector3 p,Quaternion rotation,int side,float clearance){
        foreach(var v in soleProfile[side]){
            edgeRays++;
            var corner=p+rotation*v;
            if(Physics.Raycast(corner+Vector3.up*.4f,Vector3.down,out var h,.8f,1)
                &&h.point.y+clearance+.00054f>corner.y)return false;
        }
        return true;
    }
    readonly Vector3[] previousPoint=new Vector3[2];
    readonly bool[] seenPoint=new bool[2];
    public Vector3 Aim(int side)=>previousPoint[side];
    public float PelvisAdjustment=>pelvis;
    // Translate the hips just enough to keep the requested ankle in range.
    public Vector3 HipInput {get; private set;}
    public Vector3 BaseOffset {get; private set;}
    public Vector3 LateralOffset {get; private set;}
    public Vector3 ReachOffset {get; private set;}
    float lateralMean,lateralWeight;
    bool haveMean;
    Vector3 BalanceOffset(Vector3 offset){
        var center=(Bone(HumanBodyBones.LeftUpperLeg).position+Bone(HumanBodyBones.RightUpperLeg).position)*.5f;
        HipInput=center-transform.position;
        BaseOffset=offset;
        Vector3 axis=transform.right;
        float x=Vector3.Dot(HipInput,axis);
        if(!haveMean){lateralMean=x;haveMean=true;}
        float dt=Time.deltaTime;
        // Preserve the ordinary lateral sway. Damp only the excursion
        // outside the per-second free travel of the incoming pose.
        lateralMean=MoveTowards(lateralMean,x,.18f*dt);
        lateralMean=Lerp(lateralMean,x,1-Exp(-dt/.06f));
        float side=Abs(Vector3.Dot(travel,axis));
        float forward=Abs(Vector3.Dot(travel,transform.forward));
        float amount=SmoothStep(0,1,InverseLerp(.35f,1.6f,side-forward));
        lateralWeight=Lerp(lateralWeight,amount,1-Exp(-dt/.065f));
        LateralOffset=axis*(Clamp(lateralMean-x,-.035f,.035f)*lateralWeight);
        offset+=LateralOffset;
        ReachOffset=LoadShift(offset);
        return offset+ReachOffset;
    }
    [System.NonSerialized] public bool projectTrial,reserveTrial;
    Vector3 retainedLoad;
    Vector3 LoadShift(Vector3 bodyOffset){
        Vector3 shift=Vector3.zero;
        for(int j=0;j<2;j++){
            Vector3 hip=Bone(j==0?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg).position;
            Vector3 knee=Bone(j==0?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg).position;
            Vector3 ankle=Bone(j==0?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot).position;
            float length=(hip-knee).magnitude+(knee-ankle).magnitude;
            Vector3 toward=previousPoint[j]-(hip+bodyOffset+shift);
            float error=toward.magnitude-length+.006f;
            float ease=.06f;
            float correction=error>ease?error:Pow(Max(0,error+ease),2)/(4*ease);
            shift+=toward.normalized*correction;
        }
        // Unload more gradually than the leg acquires support. Carry only
        // the component not already supplied by this frame's reach solve.
        var release=retainedLoad-shift;
        if(Vector3.Dot(release,retainedLoad)>0)
            shift+=release*Exp(-Time.deltaTime/.044f);
        retainedLoad=Vector3.ClampMagnitude(shift,corridorStudy>=11?.2f:reserveTrial?.15f:.115f);
        if(projectTrial){
            // Recheck both legs after unloading. Correct only residual overreach.
            for(int pass=0;pass<3;pass++){
                bool corrected=false;
                for(int j=0;j<2;j++){
                    var hip=Bone(j==0?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg).position;
                    var knee=Bone(j==0?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg).position;
                    var ankle=Bone(j==0?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot).position;
                    var axis=previousPoint[j]-(hip+bodyOffset+retainedLoad);
                    float extra=axis.magnitude-(hip-knee).magnitude-(knee-ankle).magnitude+.003f;
                    if(extra<=.00001f)continue;
                    retainedLoad=Vector3.ClampMagnitude(retainedLoad+axis.normalized*extra,.155f);
                    corrected=true;
                }
                if(!corrected)break;
            }
        }
        return retainedLoad;
    }
    bool online,armReady;
    Vector3 armSample,armVelocity;
    float nextStep,previousYaw;
    int movingSide;
    public void PrepareOnline(){
        online=true;
        previousYaw=transform.eulerAngles.y;
        plan=new[]{new List<StepTarget>(),new List<StepTarget>()};
        for(int side=0;side<2;side++){
            var idle=Anchor(transform.position,previousYaw,side,elapsed,false);
            plan[side].Add(idle);plan[side].Add(idle);
        }
    }
    readonly Vector3[][] soleProfile=new Vector3[2][];
    // This route starts on a level slab with both feet in neutral orientation.
    void CacheSoles(){
        if(!balanceTrial || route!=null || !online || elapsed<.35f || elapsed>.6f || soleProfile[0]!=null)return;
        var mesh=new Mesh();
        try{
            foreach(var renderer in GetComponentsInChildren<SkinnedMeshRenderer>()){
                int j=renderer.name=="SoleLeft"?0:renderer.name=="SoleRight"?1:-1;
                if(j<0)continue;
                renderer.BakeMesh(mesh);
                var pts=mesh.vertices;
                var tr=renderer.transform;
                var local=Quaternion.Inverse(plan[j][1].q);
                var ankle=Bone(j==0?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot).position;
                for(int k=0;k<pts.Length;k++)pts[k]=local*(tr.position+tr.rotation*pts[k]-ankle);
                soleProfile[j]=pts;
            }
        }finally{Destroy(mesh);}
    }
    StepTarget ResampleFloor(StepTarget step,int side){
        if(!Physics.Raycast(step.p+Vector3.up*2,Vector3.down,out var h,4,1))return step;
        var f=Vector3.ProjectOnPlane(step.q*Vector3.forward,Vector3.up);
        step.q=Quaternion.LookRotation(Vector3.ProjectOnPlane(f,h.normal),h.normal);
        step.p=h.point+Vector3.up*(.099f/Max(.5f,h.normal.y));
        float up=0;
        if(soleProfile[side]!=null){
            float highest=float.NegativeInfinity;
            foreach(var v in soleProfile[side]){
                var probe=step.p+step.q*v;
                if(Physics.Raycast(probe+Vector3.up*.4f,Vector3.down,out var floor,.8f,1))
                    highest=Max(highest,floor.point.y-probe.y);
            }
            if(float.IsFinite(highest))step.p+=Vector3.up*(highest+.00054f);
            return step;
        }
        for(int n=0;n<=8;n++)for(int s=-1;s<=1;s+=2){
            var sole=step.p+step.q*new Vector3(s*.055f,-.0985f,-.09f+n*.04f);
            if(Physics.Raycast(sole+Vector3.up*.4f,Vector3.down,out var ground,.8f,1))
                up=Max(up,ground.point.y-sole.y);
        }
        step.p+=Vector3.up*up;
        return step;
    }
    void ChooseSupport(){
        float yaw=transform.eulerAngles.y;
        float spin=DeltaAngle(previousYaw,yaw)/Max(.001f,Time.deltaTime);
        previousYaw=yaw;
        if(elapsed<nextStep){
            if(balanceTrial){
                int j=1-movingSide;
                var end=plan[j][1];
                float remaining=end.at-elapsed;
                var velocityNow=Vector3.ProjectOnPlane(travel,Vector3.up);
                float speedNow=velocityNow.magnitude;
                if(fixedTrial&&remaining<Min(.07f,(end.at-end.begin)*.42f))return;
                if(remaining>.025f && (speedNow>2.8f || Abs(Vector3.Dot(velocityNow,transform.forward))>.5f && Abs(spin)<20 && Abs(Vector3.Dot(velocityNow,transform.right))<.15f) && (route==null || route[Clamp(RoundToInt(elapsed*120),0,route.Length-1)].w<.05f)){
                    float strideTime=Clamp(.52f/speedNow,.108f,.17f);
                    float adapt=targetTrial?SmoothStep(0,1,InverseLerp(.025f,.095f,remaining)):1;
                    float originalEnd=end.at;
                    var originalPoint=end.p;
                    end.at=Min(end.at,Max(elapsed+.035f,end.begin+strideTime));
                    if(targetTrial)end.at=Lerp(originalEnd,end.at,adapt);
                    nextStep=end.at-.0001f;
                    float lead=end.at-elapsed+strideTime*.46f;
                    var step=Anchor(transform.position+velocityNow*lead,yaw,j,end.at,false);
                    end.p=Vector3.Lerp(end.p,step.p,1-Exp(-42*Time.deltaTime*Clamp01(remaining*12)));
                    if(laneTrial)end.p=LeaveRoom(j,end.p,1);
                    if(corridorStudy>=5)end.p=SeparateBoot(j,end.p,end.q,.018f);
                    if(targetTrial)end.p=Vector3.Lerp(originalPoint,end.p,adapt);
                    plan[j][1]=route==null?ResampleFloor(end,j):end;
                }
            }
            return;
        }
        var velocity=Vector3.ProjectOnPlane(travel,Vector3.up);
        float pace=velocity.magnitude;
        float duration=Clamp(.51f/Max(pace,.1f),.155f,.285f);
        if(balanceTrial && pace>2.8f)duration=Clamp(.52f/pace,.108f,.17f);
        if(Abs(spin)>40)duration=Min(duration,balanceTrial?.118f:.19f);
        float sideways=Abs(Vector3.Dot(transform.right,velocity.normalized));
        duration=Lerp(duration,Min(duration,balanceTrial?.155f:.18f),sideways);
        Vector3 projected=transform.position+Vector3.ClampMagnitude(velocity*duration*1.42f,Lerp(.68f,.36f,sideways));
        if(balanceTrial && pace>2.8f && (route==null || route[Clamp(RoundToInt(elapsed*120),0,route.Length-1)].w<.05f))projected=transform.position+velocity*duration*1.46f;
        float direction=yaw+Clamp(spin*duration,-45,45);
        float error=0;
        int choice=movingSide;
        StepTarget best=default;
        for(int j=0;j<2;j++){
            var step=Anchor(projected,direction,j,elapsed+duration,false);
            var last=plan[j][1];
            float score=Vector3.Distance(last.p,step.p)+Quaternion.Angle(last.q,step.q)*.003f;
            if(score<.105f)continue;
            if(j==movingSide)score+=.16f;
            if(score<=error)continue;
            error=score;choice=j;best=step;
        }
        if(error==0)return;
        if(balanceTrial && sideways>.75f && pace>.3f){
            int lead=Vector3.Dot(velocity,transform.right)>0?1:0;
            var across=transform.right;
            var width=Vector3.Dot(plan[1][1].p-plan[0][1].p,across);
            choice=width<.44f?lead:1-lead;
            best=Anchor(projected,direction,choice,elapsed+duration,false);
            float sep=Vector3.Dot(best.p-plan[1-choice][1].p,across)*(choice==0?-1:1);
            if(sep<.17f)best.p+=across*((.17f-sep)*(choice==0?-1:1));
        }
        if(balanceTrial){
            var support=plan[1-choice][1];
            var outside=best.q*Vector3.right*(choice==0?-1:1);
            var delta=best.p-support.p;
            float angle=Quaternion.Angle(best.q,support.q)*Deg2Rad;
            float minWidth=.17f+.20f*Abs(Sin(angle));
            float width=Vector3.Dot(delta,outside);
            if(Abs(Vector3.Dot(delta,best.q*Vector3.forward))<.34f && width<minWidth)
                best.p+=outside*(minWidth-width);
        }
        if(laneTrial)best.p=LeaveRoom(choice,best.p,1);
        if(corridorStudy>=5)best.p=SeparateBoot(choice,best.p,best.q,.018f);
        if(balanceTrial && route==null)best=ResampleFloor(best,choice);
        if(arcTrial)best.climb=SmoothStep(0,1,InverseLerp(.055f,.115f,best.p.y-plan[choice][1].p.y));
        best.begin=Max(elapsed-Time.deltaTime,nextStep);
        best.at=best.begin+duration;
        plan[choice][0]=plan[choice][1];plan[choice][1]=best;
        movingSide=1-choice;nextStep=best.at-.0001f;
    }
    void ApplyPlan(int j,AvatarIKGoal goal,Vector3 animated,ref float lower){
        if(corridorStudy>=9&&j==0)for(int k0=0;k0<2;k0++){
            frameFoot[k0]=previousPoint[k0];frameFacing[k0]=solvedFacing[k0];
        }
        if(online && j==0)ChooseSupport();
        var steps=plan[j];int k=1;
        while(k<steps.Count-1 && elapsed>steps[k].at)k++;
        var a0=steps[k-1];var a1=steps[k];
        float u=InverseLerp(a1.begin,a1.at,elapsed);
        float blend=SmoothStep(0,1,u);
        // Leave time for the toe to clear a riser before advancing.
        if(balanceTrial && route==null){
            float rise=a1.p.y-a0.p.y;
            float bias=Sign(rise)*InverseLerp(.075f,.19f,Abs(rise));
            blend=SmoothStep(0,1,u-.13f*bias*Sin(PI*u)*SmoothStep(1,0,2*Abs(u-(rise>0?0:1))));
        }
        if(settleTrial&&balanceTrial&&route==null){
            // Keep horizontal travel small during toe-off and landing.
            float edge=Min(blend,1-blend);
            float adjustment=.75f*edge*(1-SmoothStep(0,1,edge/.12f));
            blend+=blend<.5f?-adjustment:adjustment;
        }
        if(edgeTrial&&balanceTrial&&route==null){
            float edge=Min(blend,1-blend);
            float level=1-SmoothStep(0,1,InverseLerp(.02f,.08f,Abs(a1.p.y-a0.p.y)));
            float change=.45f*edge*Exp(-edge/.04f)*level;
            blend+=blend<.5f?-change:change;
        }
        float liftBlend=blend;
        if(plantTrial){
            // Spend more of the available stride advancing on long descents.
            float span=Vector3.ProjectOnPlane(a1.p-a0.p,Vector3.up).magnitude;
            float speed=span/Max(.01f,a1.at-a1.begin);
            float amount=SmoothStep(0,1,InverseLerp(6,10,speed))*SmoothStep(0,1,InverseLerp(.04f,.15f,a0.p.y-a1.p.y));
            float lead=rampTrial?RampProgress(u/.915f):SmoothStep(0,1,Clamp01(u/.87f));
            if(coastTrial)amount*=1-SmoothStep(0,1,InverseLerp(5,30,Abs(DeltaAngle(transform.eulerAngles.y,reviewYaw))));
            blend=Lerp(blend,lead,amount);
        }
        if(arcTrial&&balanceTrial&&route==null){
            // Let a climbing foot lift away from the edge before it swings.
            float climb=a1.climb;
            float delayed=SmoothStep(0,1,InverseLerp(.21f,1,u));
            blend=Lerp(blend,delayed,climb);
            float edge=Min(blend,1-blend);
            float change=.58f*edge*Exp(-edge/.055f);
            blend+=blend<.5f?-change:change;
            liftBlend=Lerp(liftBlend,SmoothStep(0,1,Min(1,u*2)),climb);
        }
        var point=Vector3.Lerp(a0.p,a1.p,blend);
        if(arcTrial||plantTrial)point.y=Lerp(a0.p.y,a1.p.y,liftBlend);
        if(balanceTrial && u>0 && u<1){
            var planted=plan[1-j][1].p;
            var delta=Vector3.ProjectOnPlane(point-planted,Vector3.up);
            if(laneTrial)point=LeaveRoom(j,point,SmoothStep(0,1,Min(u,1-u)*5));
            else if(delta.magnitude<.17f){
                var outside=transform.right*(j==0?-1:1);
                point+=Vector3.Slerp(delta.sqrMagnitude>.0001f?delta.normalized:outside,outside,.35f)*(.17f-delta.magnitude)*SmoothStep(0,1,Clamp01(Min(u,1-u)*4));
            }
        }
        if(sweepTrial&&u>0&&u<1){
            var support=plan[1-j][1];
            var away=transform.right*(j==0?-1:1);
            var delta=point-support.p;
            float turning=SmoothStep(0,1,InverseLerp(10,60,Quaternion.Angle(support.q,transform.rotation)));
            float close=1-SmoothStep(0,1,InverseLerp(.13f,.35f,Abs(Vector3.Dot(delta,transform.forward))));
            float swing=SmoothStep(0,1,Min(u,1-u)*4);
            float extra=Clamp(.23f+.095f*turning-Vector3.Dot(delta,away),0,.165f);
            if(curveTrial){
                var radial=Vector3.ProjectOnPlane(delta,Vector3.up);
                float running=SmoothStep(0,1,InverseLerp(2.1f,3.4f,Vector3.ProjectOnPlane(travel,Vector3.up).magnitude));
                float need=Clamp(.26f+.125f*turning-Vector3.Dot(delta,away),0,.245f);
                if(marginTrial)need+=.031f*turning*SmoothStep(0,1,need/.08f);
                var lateral=away*(close*swing*need);
                var arc=radial.normalized*(Clamp(.35f-radial.magnitude,0,.09f)*turning*swing);
                point+=Vector3.Lerp(lateral,arc,running);
                if(corridorStudy==1||corridorStudy==2){
                    // Keep the passing boot on its own side of the planted foot.
                    var anchor=support.p;
                    var axis=Vector3.ProjectOnPlane(support.q*Vector3.right,Vector3.up).normalized*(j==0?-1:1);
                    var d=point-anchor;
                    float urgency=SmoothStep(0,1,InverseLerp(12,55,Quaternion.Angle(support.q,a1.q)));
                    float gate=1-SmoothStep(0,1,InverseLerp(.24f,.43f,d.magnitude));
                    float weight=gate*urgency*SmoothStep(0,1,Min(u,1-u)*6);
                    if(corridorStudy==1)point+=axis*(Clamp(.225f-Vector3.Dot(d,axis),0,.15f)*weight);
                    else{
                        var flat=Vector3.ProjectOnPlane(d,Vector3.up);
                        var outward=(flat.normalized+axis*.65f).normalized;
                        point+=outward*(Clamp(.31f-flat.magnitude,0,.155f)*weight);
                    }
                }
            }else point+=away*(close*swing*extra);
        }
        float height=.1f+Abs(a1.p.y-a0.p.y)*(online?.95f:.72f);
        if(balanceTrial && route==null)height=.10f+.35f*Min(.35f,Abs(a1.p.y-a0.p.y));
        if(balanceTrial && u>0 && u<1){
            float turnAngle=Quaternion.Angle(a0.q,a1.q);
            float mismatch=Quaternion.Angle(plan[1-j][1].q,a1.q);
            float turning=SmoothStep(0,1,InverseLerp(15,60,Max(turnAngle,mismatch)));
            height+=.055f*turning;
            var away=Vector3.ProjectOnPlane(point-plan[1-j][1].p,Vector3.up);
            point+=away.normalized*(.035f*turning*Sin(PI*u));
        }
        if(plantTrial){
            float settle=SmoothStep(0,1,InverseLerp(.78f,.965f,u));
            if(rampTrial)settle*=1-SmoothStep(0,1,InverseLerp(5,30,Abs(DeltaAngle(transform.eulerAngles.y,reviewYaw))));
            if(softTrial){
                float walk=1-SmoothStep(0,1,InverseLerp(2,3,Vector3.ProjectOnPlane(travel,Vector3.up).magnitude));
                settle=Lerp(settle,SmoothStep(0,1,InverseLerp(.68f,.94f,u)),walk);
            }
            point.x=Lerp(point.x,a1.p.x,settle);
            point.z=Lerp(point.z,a1.p.z,settle);
        }
        point.y+=Sin(PI*u)*height;
        var orientation=Quaternion.Slerp(a0.q,a1.q,blend);
        if(corridorStudy>=6&&u>0&&u<1)
            point=SeparateBoot(j,point,orientation,.018f);
        if(corridorStudy==4&&u>0&&u<1){
            float weight=SmoothStep(0,1,Min(u,1-u)*8);
            point=Vector3.Lerp(point,SeparateLanding(j,point,orientation,.334f),weight);
        }
        if(u>0 && u<1){
            float raise=0;
            float clearance=0;
            if(balanceTrial && route==null){
                float remaining=Min(Vector3.Distance(point,a0.p),Vector3.Distance(point,a1.p));
                clearance=.021f*SmoothStep(0,1,InverseLerp(0,.035f,remaining));
            }
            if(balanceTrial && route==null && soleProfile[j]!=null){
                foreach(var v in soleProfile[j]){
                    var p=point+orientation*v;
                    if(Physics.Raycast(p+Vector3.up*.4f,Vector3.down,out var floor,.8f,1))
                        raise=Max(raise,floor.point.y-p.y+clearance+.00054f);
                }
            }else for(int n=0;n<=8;n++)for(int side=-1;side<=1;side+=2){
                var probe=point+orientation*new Vector3(side*.047f,-.0985f,online?-.088f+n*.04f:-.078f+n*.036f);
                if(Physics.Raycast(probe+Vector3.up*.4f,Vector3.down,out var surface,.8f,1))
                    raise=Max(raise,surface.point.y-probe.y+clearance);
            }
            point.y+=raise;
            if(edgeTrial&&seenPoint[j]&&soleProfile[j]!=null&&u<.75f){
                // When the toe meets a riser, spend the available lift before advancing.
                var start=previousPoint[j];
                float cap=start.y+7.5f*Time.deltaTime;
                if(point.y>cap&&raise>0){
                    edgeAttempts++;
                    start.y=cap;
                    if(FitsEdge(start,orientation,j,clearance)){
                        var end=point;
                        end.y=cap;
                        for(int pass=0;pass<5;pass++){
                            var test=(start+end)*.5f;
                            if(FitsEdge(test,orientation,j,clearance))start=test;
                            else end=test;
                        }
                        edgeChanges++;
                        point=start;
                    }
                }
            }
        }
        if(balanceTrial){
            if(seenPoint[j]){
                var requested=point;
                point=Vector3.MoveTowards(previousPoint[j],point,14.5f*Time.deltaTime);
                if(corridorStudy>=7&&u>0&&(u<1||(point-requested).sqrMagnitude>.0000001f))
                    point=PassSupport(j,point,orientation);
                if(descentLimit>0&&route==null&&(arcTrial||a1.p.y<a0.p.y-.075f))
                    if(!pivotTrial||u<1)
                        point.y=Max(point.y,previousPoint[j].y-descentLimit*Time.deltaTime);
                if(pivotTrial&&soleProfile[j]!=null&&(point-requested).sqrMagnitude>.0000001f){
                    // Retain clearance while the ankle is still travelling toward the landing.
                    float pending=Vector3.ProjectOnPlane(requested-point,Vector3.up).magnitude;
                    float clearance=landingTrial?.018f*SmoothStep(0,1,InverseLerp(.003f,.04f,pending)):0;
                    float floorLift=0;
                    foreach(var v in soleProfile[j]){
                        var p=point+orientation*v;
                        if(Physics.Raycast(p+Vector3.up*.4f,Vector3.down,out var hit,.8f,1))
                            floorLift=Max(floorLift,hit.point.y-p.y+.00054f+clearance);
                    }
                    point.y+=floorLift;
                    if(corridorStudy>=14&&floorLift>0){
                        var origin=previousPoint[j];
                        float limit=14.5f*Time.deltaTime;
                        if((point-origin).sqrMagnitude>limit*limit){
                            float dy=Abs(point.y-origin.y);
                            if(dy<limit){
                                var candidate=origin+Vector3.ClampMagnitude(Vector3.ProjectOnPlane(point-origin,Vector3.up),Sqrt(limit*limit-dy*dy));
                                candidate.y=point.y;
                                if(FitsEdge(candidate,orientation,j,clearance))point=candidate;
                                else if(corridorStudy>=15){
                                    // Reserve a little vertical room and retry toward the origin.
                                    var flat=Vector3.ProjectOnPlane(point-origin,Vector3.up);
                                    for(int retry=1;retry<=6;retry++){
                                        float rise=Lerp(dy,limit,retry/6f);
                                        float run=Sqrt(Max(0,limit*limit-rise*rise));
                                        var next=origin+Vector3.ClampMagnitude(flat,run)+Vector3.up*rise;
                                        if(FitsEdge(next,orientation,j,clearance)){point=next;break;}
                                    }
                                }
                            }
                        }
                    }
                }
            }
            seenPoint[j]=true;previousPoint[j]=point;
        }
        lower=Min(lower,Min(point.y-animated.y,-.045f-Max(0,transform.position.y+.099f-point.y)*.64f));
        if(online){
            float horizontal=Vector3.ProjectOnPlane(point-transform.position,Vector3.up).magnitude;
            lower=Min(lower,-.045f-(balanceTrial?.115f:.1f)*InverseLerp(.27f,.55f,horizontal));
        }
        a.SetIKPositionWeight(goal,1);
        a.SetIKPosition(goal,point);
        a.SetIKRotationWeight(goal,1);
        if(corridorStudy>=9)solvedFacing[j]=orientation;
        a.SetIKRotation(goal,orientation);
        checks++;
    }
}
#endif
