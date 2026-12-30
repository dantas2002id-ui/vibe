using UnityEngine;
using UnityEngine.InputSystem;
using Random=UnityEngine.Random;

public partial class Sanctuary {
    bool onTrail,trailFilm;
    Transform pathRoot;
    float launchLean,jumpClock,air,crouch,lean,lookTurn;
    Vector3 trailCamera,trailFollow;
    int leaps,landings,rolls;
    float peakHeight,rollTravel;
    const float PathEnd=34;
    static float Bend(float z)=>2.25f*Mathf.Sin(.31f*z);
    static Vector3 TrailPoint(float z,float offset=0)=>V(Bend(z)+offset,0,z);
    void BuildTrail(){
        var seed=Random.state;Random.InitState(807);
        var arena=terrain;
        terrain=pathRoot=Node(transform,"Trilha do Vale",Vector3.zero);
        var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);
        var b=new GroveBatch(cube.GetComponent<MeshFilter>().sharedMesh);
        Destroy(cube);
        b.Block(V(0,-.16f,16),V(58,.31f,86),"ffffff",mode:0);
        for(int i=0;i<1550;i++){
            float z=R(-9,46),x=R(-5,5);
            var pos=TrailPoint(z,x);
            if(Mathf.Abs(x)>1.65f){
                if(i%2==0)Grass(b,pos,R(.1f,.46f));
                if(i%12==0)Fern(b,pos,R(.24f,.69f));
                if(i%39==0)Mushrooms(b,pos);
                if(i%6==0){
                    float h=R(.16f,.74f);
                    b.Block(pos,V(h*1.4f,h,h),"475152",i*37);
                    b.Block(pos+Vector3.up*.48f*h,V(h*1.33f,.058f,h*.95f),"506644",i*37);
                }
            }
            b.Block(pos,V(R(.047f,.16f),.019f,R(.027f,.08f)),i%5==0?"c27e3c":i%3==0?"824532":"58483e",i*51);
        }
        for(int i=0;i<7;i++){
            float z=i*5+3;
            Vector3 post=TrailPoint(z,i%2==0?-2:2);
            b.Block(post,V(.14f,2.3f,.14f),"51342b");
            b.Block(post+Vector3.up*1.62f,V(.43f,.1f,.43f),"392826");
            b.Block(post+Vector3.up*1.73f,V(.26f,.16f,.26f),"392826",45);
            b.Block(post+Vector3.up*1.86f,V(.085f,.15f,.085f),"6e4533");
            Halo(terrain,post+Vector3.up*1.44f,.72f,0);
            b.Block(post+Vector3.up*1.38f,V(.22f,.41f,.22f),"ffc46b",mode:1);
            b.Block(post+Vector3.up*1.28f,V(.27f,.033f,.27f),"3d2721");
            b.Block(post+Vector3.up*1.14f,V(.31f,.09f,.31f),"30212b");
            for(int j=0;j<4;j++)b.Block(post+Vector3.up*1.38f+Dir(45+j*90)*.16f,V(.035f,.42f,.035f),"382426");
        }
        for(int i=-1;i<=1;i+=2){
            var p=TrailPoint(35.5f,i*1.65f);
            for(int j=0;j<7;j++)b.Block(p+Vector3.up*(.28f+j*.53f),V(.82f,.5f,.9f),"5e5656",j*3,mode:.75f);
        }
        b.Block(TrailPoint(35.5f)+Vector3.up*3.94f,V(4.6f,.46f,1.04f),"716259",mode:.75f);
        Place(b,Vector3.zero);
        for(int side=-1;side<=1;side+=2)for(int ring=0;ring<4;ring++)
        for(float z=-13;z<53;z+=R(2.1f,3.5f)){
            var pos=TrailPoint(z,side*(3.65f+ring*3.48f+R(-.37f,.72f)));
            Tree(b,R(.57f,1.12f),ring);
            Place(b,pos);
        }
        terrain=arena;Random.state=seed;
    }
    void EnterTrail(bool enable){
        if(enable&&!pathRoot)BuildTrail();
        onTrail=enable;
        terrain.gameObject.SetActive(!enable);
        pathRoot.gameObject.SetActive(enable);
        guard.root.gameObject.SetActive(!enable);
        hero.arm.gameObject.SetActive(!enable);
        woods.SetFloat("_Trail",enable?1:0);
        ResetFight();ClearMagic();
        if(!enable){Pose(hero);Pose(guard);return;}
        leaps=landings=rolls=0;
        launchLean=peakHeight=rollTravel=air=crouch=lean=lookTurn=0;jumpClock=-1;
        locked=false;view=Dir(33);
        hero.root.position=trailCamera=trailFollow=Vector3.zero;
        hero.Face(view);Pose(hero);
    }
    void TrailUpdate(Keyboard k,Mouse m,float dt){
        Vector3 input=Vector3.zero;
        bool roll=false,jump=false,run=false;
        if(trailFilm){
            int n=frame;
            float direction=n<112?1:n<153||n>=502?-1:1;
            float z=hero.pos.z;
            float offset=n>=112&&n<153?-.71f:n>=153&&n<209?.68f:0;
            if(n>=19&&n<646)input=(TrailPoint(z+direction*.95f,offset)-hero.pos).normalized;
            run=n>=183&&n<308||n>=418&&n<482;
            roll=n==211||n==401;
            jump=n==265||n==472||n==585;
        }else if(k!=null){
            if(k.rKey.wasPressedThisFrame)EnterTrail(true);
            ReadView(m,dt);
            input=(viewRight*(k.dKey.ReadValue()-k.aKey.ReadValue())+view*(k.wKey.ReadValue()-k.sKey.ReadValue())).normalized;
            run=k.leftShiftKey.isPressed;
            roll=k.spaceKey.wasPressedThisFrame;
            jump=k.fKey.wasPressedThisFrame;
        }
        if(roll&&hero.move==Move.Idle&&jumpClock<0){
            hero.StartMove(Move.Roll);
            if(input.sqrMagnitude>.01f)hero.rollDir=input;
            rolls++;rollTravel=0;
        }else if(jump&&hero.move==Move.Idle&&jumpClock<0){
            jumpClock=0;leaps++;
        }
        while(dt>.000001f){
            float h=Mathf.Min(dt,1f/120);
            TrailStep(input,run,h);dt-=h;
        }
        Pose(hero);
        if(trailFilm&&frame==688)Debug.Log($"TRAIL z={hero.pos.z:F2} jumps={leaps} landed={landings} peak={peakHeight:F2} rolls={rolls} lastRoll={rollTravel:F2}");
    }
    void TrailStep(Vector3 input,bool run,float dt){

        var f=hero;
        Vector3 p=f.pos;p.y=0;
        float delta=input.sqrMagnitude>.01f?Vector3.SignedAngle(f.root.forward,input,Vector3.up):0;
        float turn=Mathf.Clamp(delta/82,-1,1);
        bool rolling=f.move==Move.Roll;
        f.age+=dt;float age=f.age;
        if(rolling){
            float dist=RollDistance(age)-RollDistance(age-dt);
            p+=f.rollDir*dist;rollTravel+=dist;
            if(age>=.49f)f.StartMove(Move.Idle);
        }
        if(jumpClock>=0){
            jumpClock+=dt;
            float t=Mathf.Clamp01((jumpClock-.11f)/.66f);
            air=4*t*(1-t);
            crouch=Ease(jumpClock/.072f)*(1-Ease((jumpClock-.072f)/.096f))
                +Ease((jumpClock-.735f)/.089f)*(1-Ease((jumpClock-.824f)/.19f));
            if(jumpClock>=1.02f){jumpClock=-1;landings++;}
        }
        float control=rolling?Ease((age-.33f)/.16f):1;
        float response=1-Mathf.Exp(-10*dt);
        lean=Mathf.Lerp(lean,turn*control,response);
        lookTurn=Mathf.Lerp(lookTurn,turn*control,1-Mathf.Exp(-16*dt));
        var target=rolling?f.rollDir:input;
        if(target.sqrMagnitude>.01f){
            float angle=Vector3.SignedAngle(f.root.forward,target,Vector3.up);
            float rate=rolling?410:air>0?155:495;
            f.root.rotation=Quaternion.AngleAxis(Mathf.Clamp(angle*(1-Mathf.Exp(-14*dt)),-rate*dt,rate*dt),Vector3.up)*f.root.rotation;
        }
        float brake=1-.84f*Ease((Mathf.Abs(delta)-34)/112);
        Vector3 desired=input*((run?4.6f:1.83f)*control*brake);
        float room=desired.z>0?PathEnd-p.z:p.z+.9f;
        desired.z=Mathf.Sign(desired.z)*Mathf.Min(Mathf.Abs(desired.z),Mathf.Sqrt(24*Mathf.Max(room,0)));
        float accel=air>0?4.4f:input==Vector3.zero?14:run?19:13;
        float impulse=Mathf.Clamp(Vector3.Dot(desired-f.velocity,f.root.forward)*.53f,-.65f,1);
        launchLean=Mathf.Lerp(launchLean,rolling?0:impulse,1-Mathf.Exp(-12*dt));
        f.velocity=Vector3.MoveTowards(f.velocity,desired,accel*dt);
        p+=f.velocity*dt;
        p.z=Mathf.Clamp(p.z,-.9f,PathEnd);
        p.x=Mathf.Clamp(p.x,Bend(p.z)-2.21f,Bend(p.z)+2.21f);
        float distance=Vector3.Distance(p,V(f.pos.x,0,f.pos.z));
        if(!rolling&&dt>.0001f&&distance<dt*.001f&&air<=0)f.velocity=Vector3.zero;
        if(!rolling)f.step+=distance*Mathf.Lerp(5.48f,3.9f,Ease((f.velocity.magnitude-1.8f)/2.8f))*(1-air);
        p.y=air*1.01f;peakHeight=Mathf.Max(peakHeight,p.y);
        f.root.position=p;
    }
    bool TrailCheck(){
        EnterTrail(true);
        bool valid=true;
        float outwards=0,travel=0,shrug=0;
        hero.velocity=hero.root.forward*4.6f;
        for(int j=0;j<72;j++){
            hero.step=j*Mathf.PI/36;
            Pose(hero);
            for(int side=0;side<2;side++){
                var origin=clavicles[side].localPosition;
                var upper=elbows[side]-origin;
                outwards=Mathf.Max(outwards,Mathf.Abs(upper.x));
                travel=Mathf.Max(travel,Mathf.Abs(upper.z));
                shrug=Mathf.Max(shrug,Mathf.Abs(origin.y-1.255f));
            }
        }
        Debug.Log($"ARMS out={outwards:F3} sweep={travel:F3} lift={shrug:F3}");
        valid&=outwards<.065f&&travel>.18f&&shrug<.015f;
        foreach(int hz in new[]{30,60,90,144}){
            EnterTrail(true);
            float dt=1f/hz;
            jumpClock=0;
            for(int j=0;j<hz*2;j++)TrailStep(Vector3.forward,false,dt);
            float radius=Vector3.Distance(hero.pos,Vector3.zero);
            valid&=landings==1&&Mathf.Abs(peakHeight-1.01f)<.005f&&hero.pos.y==0&&radius>3;
            hero.StartMove(Move.Roll);hero.rollDir=Vector3.forward;
            for(int j=0;j<hz;j++)TrailStep(Vector3.zero,false,dt);
            valid&=hero.move==Move.Idle&&Mathf.Abs(rollTravel-2.88f)<.01f;
        }
        EnterTrail(true);
        for(int n=0;n<60;n++){
            float remaining=1f/30;
            while(remaining>.000001f){
                float dt=Mathf.Min(remaining,1f/120);
                TrailStep(Vector3.forward,false,dt);remaining-=dt;
            }
        }
        valid&=hero.pos.z>3.4f;
        EnterTrail(false);
        valid&=guard.root.gameObject.activeSelf&&hero.arm.gameObject.activeSelf&&terrain.gameObject.activeSelf&&!pathRoot.gameObject.activeSelf;
        Debug.Log("TRAIL regression "+valid);
        return valid;
    }
    void TrailView(){
        var ground=hero.pos;ground.y=0;
        trailCamera=Vector3.SmoothDamp(trailCamera,ground,ref trailFollow,.135f);
        if(trailFilm){
            float arc=frame<115?26:frame<167?-28:frame<254?78:frame<370?14:frame<424?-61:frame<502?0:24;
            var along=TrailPoint(ground.z+1.3f)-TrailPoint(ground.z-.7f);
            view=Vector3.Slerp(view,Quaternion.AngleAxis(arc,Vector3.up)*along.normalized,1-Mathf.Exp(-3.3f*Time.deltaTime));
        }
        var focus=trailCamera+Vector3.up*(1.05f+.26f*air)+view*.62f;
        var eye=trailCamera-view*3.65f+Vector3.up*(1.93f+.18f*air)+viewRight*.54f;
        // Retract the camera at bends before a trunk occludes the player.
        float margin=Mathf.Abs(eye.x-Bend(eye.z));
        if(margin>2.54f)eye.x=Bend(eye.z)+Mathf.Sign(eye.x-Bend(eye.z))*2.54f;
        if(trailFilm){
            float profile=Ease((frame-165)/18f)*(1-Ease((frame-247)/12f));
            profile+=Ease((frame-366)/20f)*(1-Ease((frame-498)/17f));
            eye.y=Mathf.Lerp(eye.y,1.12f,profile);
            focus.y-=.22f*profile;
        }
        cam.fieldOfView=49;
        cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));
        woods.SetFloat("_Leap",air);
    }
}
