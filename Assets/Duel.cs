using UnityEngine;
using UnityEngine.InputSystem;

public partial class Sanctuary
{
    const float DefaultDuelRadius=7.1f;
#if UNITY_EDITOR
    static float DuelRadius=DefaultDuelRadius;
#else
    const float DuelRadius=DefaultDuelRadius;
#endif
    enum Move { Idle, Light, Heavy, Roll, Hurt, Thrust, Ice, RayCast, Block, Stun, Rush, Flurry, Sidestep, Execute, Punish }
    class Fighter {
        public Transform root,body,arm;
        public Transform[] gloves=new Transform[2];
        public Vector3 freeHand,previousHand;
        public Transform[] feet=new Transform[2];
        public Renderer blade;
        public int hp;
        public float posture,quiet;
        public Move move;
        public float age,step,recoil;
        public Vector3 velocity,knock,momentum,rollDir,rushLanding;
        public Quaternion fromTorso,fromSword;
        public Vector3 fromHand,fromHip,stepOrigin;
        public readonly Vector3[] priorFeet=new Vector3[2];
        public readonly Vector3[] priorFists=new Vector3[2];
        public readonly Quaternion[] priorWrists=new Quaternion[2];
        public float stepTravel;
        public float blendTime;
        public Transform cape;
        public Transform[] thighs=new Transform[2], upper=new Transform[2], lower=new Transform[2];
        public bool attacking=>move==Move.Light||move==Move.Heavy||move==Move.Thrust||move==Move.Rush||move==Move.Flurry;
        public bool hit;
        public Vector3 pos {get=>root.position; set=>root.position=Vector3.ClampMagnitude(value,DuelRadius);}
        public void Face(Vector3 dir){ if(dir.sqrMagnitude>.001f) root.forward=dir; }
        public void StartMove(Move next){
            stepOrigin=pos;
            stepTravel=0;
            for(int i=0;i<2;i++){
                priorFeet[i]=root.InverseTransformPoint(feet[i].position);
                priorFists[i]=root.InverseTransformPoint(gloves[i].position);
                priorWrists[i]=Quaternion.Inverse(root.rotation)*gloves[i].rotation;
            }
            previousHand=freeHand;
            fromTorso=body.localRotation; fromSword=arm.localRotation;
            fromHand=arm.localPosition; fromHip=body.localPosition;
            blendTime=next==Move.Hurt?.035f:next==Move.Light?.075f:.09f;
            momentum=next==Move.Light||next==Move.Heavy?velocity:Vector3.zero;
            if(next==Move.Rush)rushLanding=pos+root.forward*RushDistance(.65f);
            if(next==Move.Roll) rollDir=root.forward;
            if(next!=Move.Idle) velocity=Vector3.zero;
            move=next; age=0; hit=false;
        }
    }
    Fighter hero,guard;
    float stamina,rest,delay,shake,freeze;
    bool locked=true;
    Camera cam;
    RenderTexture pixels;
    Vector3 right=V(1,0,1).normalized, forward=V(-1,0,1).normalized;
    bool End=>hero.hp<=0||guard.hp<=0;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch(){
#if UNITY_EDITOR
        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path is "Assets/CharacterLab/Lab.unity" or "Assets/FieldLab/Field.unity" or "Assets/MaterialLab/Surface.unity") return;
#endif
        new GameObject("Cinza").AddComponent<Sanctuary>();
    }
    Fighter Spawn(bool boss){
        Fighter f=new Fighter();
        f.root=Node(transform,boss?"Sentinela":"Errante",Vector3.zero);
        Dress(f,boss);
        if(boss) f.root.localScale=Vector3.one*1.29f;
        return f;
    }
    void Awake(){
        cam=Camera.main;
        if(!cam) cam=new GameObject("Vista").AddComponent<Camera>();
        cam.orthographic=false; cam.fieldOfView=53;
        cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=ColorOf("293d54");
        cam.transform.rotation=Quaternion.LookRotation(forward-Vector3.up*.84f);
        Stage(); InitSparks(); InitBurst(); hero=Spawn(false); guard=Spawn(true); InitMagic(); InitStudy();
        ResetFight();
        Application.targetFrameRate=90;
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-cinzaVideo")){
            StartCoroutine(RecordDemo()); return;
        }
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-trilha"))EnterTrail(true);
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-sparring")){
            RunSeries(); common=false; StartPractice(101); sparring=true;
        }
        if(System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-cinzaTest")) StartCoroutine(Check());
    }
    void ResetFight(){
        hero.hp=MaxHeroLife; guard.hp=EnemyLife;
        guard.root.localScale=Vector3.one*(common?1:1.29f);
        foreach(var plate in knightPlates)plate.enabled=common;
        foreach(var horn in horns)horn.gameObject.SetActive(false);
        trollRoot.gameObject.SetActive(!common);
        guard.arm.gameObject.SetActive(common);
        pulse=0; lastStrike=plannedStrike=Move.Idle;
        coverWindup=coverReturn=false;
        reactionWait=0; considered=false; enemyParry=false;
        hero.posture=guard.posture=hero.quiet=guard.quiet=0; stamina=100; delay=1.4f; rest=shake=freeze=0;
        pending=Move.Idle;  sparkAge=1; combo=0; chainTime=0; locked=true;
        PlanPause(true);
        ForgetSpells(10); ResetImpact();
        ResetView(); ResetMagic(); ResetDefense(); view=right; centerFollow=-right*2.65f;
        foreach(var f in new[]{hero,guard}){f.step=f.recoil=0; f.velocity=f.knock=Vector3.zero;}
        UpdateSparks();
        hero.pos=-right*2.65f; guard.pos=right*2.65f;
        hero.Face(right); guard.Face(-right);
        hero.StartMove(Move.Idle); guard.StartMove(Move.Idle);
        hero.blendTime=guard.blendTime=0;
    }
    void LateUpdate(){
        woods.SetVector("_Fighters",new Vector4(hero.pos.x,hero.pos.z,guard.pos.x,guard.pos.z));
        int h=natural?Mathf.Max(720,Screen.height):360;
        int w=Mathf.Max(2,Mathf.RoundToInt((float)h*Screen.width/Mathf.Max(1,Screen.height)));
        if(!pixels||pixels.width!=w||pixels.height!=h){
            if(pixels){cam.targetTexture=null; pixels.Release(); Destroy(pixels);}
            pixels=new RenderTexture(w,h,24){filterMode=natural?FilterMode.Bilinear:FilterMode.Point,antiAliasing=1};
            cam.targetTexture=pixels;
        }
        StudyLight();
        if(onTrail){TrailView();return;}
        if(!common)TrollPose();
        FollowCamera();
        if(fencing&&frame<510)FilmSword();
        if(PortraitShot)FilmPortrait();
    }
    void OnDestroy(){
        Cursor.lockState=CursorLockMode.None;
        if(cam) cam.targetTexture=null;
        if(pixels) Destroy(pixels);
        foreach(var mesh in forestMeshes) Destroy(mesh);
        foreach(var glow in glows)if(glow)Destroy(glow);
        Destroy(woods);
        if(seals!=null)foreach(var seal in seals) Destroy(seal);
        if(serif) Destroy(serif);
        foreach(var m in palette.Values) Destroy(m);
    }
    Vector3 centerFollow,queuedDirection;
    Move pending;
    int combo;
    float chainTime;
    bool Finisher(Fighter f)=>f==hero&&f.move==Move.Light&&combo==3;

    float buffer;
    readonly struct Strike {
        public readonly float wind,active,recovery,reach,advance,cos;
        public readonly int damage;
        public Strike(float wind,float active,float recovery,float reach,float advance,float cos,int damage){
            this.wind=wind; this.active=active; this.recovery=recovery;
            this.reach=reach; this.advance=advance; this.cos=cos; this.damage=damage;
        }
    }
    Strike Stats(Fighter f){
        if(f==guard&&!common)return BrawlTiming(f.move);
        if(f.move==Move.Rush) return new Strike(.73f,.18f,.73f,2.82f,.38f,.18f,32);
        if(f.move==Move.Flurry) return new Strike(pulse==0?.54f:pulse==3?.32f:.18f,.105f,pulse==3?.79f:.072f,2.67f,.32f,.32f,pulse==3?19:11);
        if(f.move==Move.Thrust) return new Strike(.53f,.16f,.61f,2.68f,1.38f,.955f,20);
        if(f==guard) return new Strike(.82f,.16f,.83f,2.95f,.43f,.28f,28);
        if(f.move==Move.Heavy) return new Strike(.44f,.15f,.44f,2.64f,.54f,.28f,43);
        if(Finisher(f)) return new Strike(.27f,.15f,.42f,2.53f,.62f,.54f,36);
        if(combo==2) return new Strike(.14f,.13f,.2f,2.34f,.36f,.34f,22);
        return new Strike(.16f,.13f,.21f,2.32f,.32f,.34f,22);
    }
    void Queue(Move action,Vector3 dir){
        leftDown=false;
        pending=action;
        buffer=action==Move.Light&&hero.move==Move.Light&&combo<3?.33f:.18f; queuedDirection=dir;
    }
    void OnApplicationFocus(bool focused){if(!focused){pending=Move.Idle; leftDown=blocking=parryTap=false;}}
    void Update(){
        if(checking) return;
        float dt=Mathf.Min(Time.deltaTime,.06f);
        var k=Keyboard.current; var m=Mouse.current;
        if(k!=null&&!recording&&k.f4Key.wasPressedThisFrame)SetStudy(!natural);
        if(k!=null&&!recording&&k.f3Key.wasPressedThisFrame)EnterTrail(!onTrail);
        if(onTrail){
            if(!recording&&k!=null&&k.escapeKey.wasPressedThisFrame){EnterTrail(false);return;}
            TrailUpdate(k,m,dt);return;
        }
        if(k!=null&&k.f1Key.wasPressedThisFrame) hints=!hints;
        if(k!=null&&k.f2Key.wasPressedThisFrame){common=!common;ResetFight();}
        if(k!=null&&k.rKey.wasPressedThisFrame) ResetFight();
        if(k!=null&&k.escapeKey.wasPressedThisFrame) Application.Quit();
        DriftLights();
        UpdateBurst(dt);
        shake=Mathf.Max(0,shake-dt); sparkAge+=dt; UpdateSparks();
        if(sparring&&(End||matchTime>90)){
            Debug.Log($"LIVE finished={End} seconds={matchTime:F1} hero={hero.hp} enemy={guard.hp}");
            Application.Quit(); return;
        }
        if(End){FinishFall(dt); Cursor.lockState=CursorLockMode.None; Pose(hero);Pose(guard);return;}
        Vector3 walk=Vector3.zero;
        if(recording){TrackTarget(dt); walk=DemoInput(dt);}
        else if(sparring){TrackTarget(dt); walk=PracticeInput(dt);}
        else if(k!=null){
            if(k.tabKey.wasPressedThisFrame) locked=!locked;
            ReadView(m,dt);
            walk=(viewRight*(k.dKey.ReadValue()-k.aKey.ReadValue())+view*(k.wKey.ReadValue()-k.sKey.ReadValue())).normalized;
            if(m!=null) MouseActions(m.leftButton.wasPressedThisFrame,m.leftButton.isPressed,
                m.rightButton.wasPressedThisFrame,m.rightButton.isPressed,dt);
            if(k.spaceKey.wasPressedThisFrame) Queue(Move.Roll,walk);
            else if(k.qKey.wasPressedThisFrame) Queue(Move.Ice,walk);
            else if(k.eKey.wasPressedThisFrame) Queue(Move.RayCast,walk);
        }
        Vector3 aim=locked?guard.pos-hero.pos:view;
        AdvanceDuel(walk,aim,dt);
        Pose(hero); Pose(guard); ShowMagic();
    }
    void AdvanceDuel(Vector3 walk,Vector3 aim,float dt){
        float pause=Mathf.Min(freeze,dt); freeze-=pause; dt-=pause;
        // Short simulation steps keep the lunge and invulnerability windows aligned.
        while(dt>0&&!End&&freeze<=0){
            float step=Mathf.Min(dt,1f/120);
            Simulate(walk,aim,step); dt-=step;
        }
    }
    void Simulate(Vector3 walk,Vector3 aim,float dt){
        if(hero.move==Move.Idle&&(chainTime-=dt)<=0) combo=0;
        ForgetSpells(dt);
        AdvanceMagic(dt);
        if(End) return;
        delay-=dt; rest-=dt;
        UpdateDefense(dt);
        RecoverPosture(hero,dt); RecoverPosture(guard,dt);
        if(hero.move==Move.Stun&&hero.age>=.40f&&pending==Move.Roll&&stamina>=25){
            hero.posture=0;
            hero.StartMove(Move.Idle);
        }
        if(hero.move==Move.Idle&&CanExecute&&pending==Move.Light){
            pending=Move.Idle; hero.Face(guard.pos-hero.pos);
            hero.StartMove(Move.Execute);
        }
        if(rest<=0) stamina=Mathf.Min(100,stamina+(hero.move==Move.Block?8:25)*dt);
        React(hero,dt); React(guard,dt);
        if(hero.move==Move.Idle){
            int cost=pending==Move.Ice?16:pending==Move.RayCast?28:pending==Move.Roll?25:pending==Move.Light?18:34;
            if(pending!=Move.Idle&&stamina>=cost&&Ready(pending)){
                if(pending!=Move.Roll) hero.Face(aim);
                Spend(pending,cost);
                if(pending==Move.Roll){
                    Vector3 direction=queuedDirection==Vector3.zero?-aim:queuedDirection;
                    if(direction.sqrMagnitude>.001f) hero.rollDir=direction.normalized;
                }
                pending=Move.Idle;
            }else{
                Turn(hero,aim,dt);
                Walk(hero,walk*4.6f,dt);
            }
        }
        else if(hero.move==Move.Block){
            Turn(hero,aim,dt);
            Walk(hero,walk*2.1f,dt);
        }
        else if(hero.move==Move.Roll&&hero.age>=.32f){
            // Transfer control during landing, after invulnerability expires.
            float blend=Ease((hero.age-.32f)/.16f);
            Walk(hero,walk*(4.6f*blend),dt);
            Turn(hero,aim,dt*blend*.38f);
        }
        else if(hero.move==Move.Light||hero.move==Move.Heavy){
            Strike strike=Stats(hero);
            float recovery=hero.age-strike.wind-strike.active;
            // Chain only after the active window. A missed swing still costs stamina.
            if(hero.move==Move.Light&&combo<3&&pending==Move.Light&&stamina>=18&&recovery>=.075f){
                chainTime=.34f;
                Spend(Move.Light,18);
                pending=Move.Idle;
            }else if(hero.age<strike.wind*.65f){
                Turn(hero,aim,dt);
            }else if(recovery>strike.recovery-.105f&&pending==Move.Idle){
                Walk(hero,walk*1.65f*Ease((recovery-strike.recovery+.105f)/.105f),dt);
            }
        }
        if((buffer-=dt)<=0) pending=Move.Idle;
        Vector3 diff=hero.pos-guard.pos;
        ConsiderDefense(diff,dt);
        if(guard.move==Move.Idle){
            Turn(guard,diff,dt);
            if(delay>0) Think(diff,dt);
            else Approach(diff,dt);
        }
        Tick(hero,guard,dt);
        if(!End&&freeze<=0) Tick(guard,hero,dt);
        if(End) ClearMagic();
        diff=hero.pos-guard.pos;
        if(diff.magnitude<1.04f){
            Vector3 push=(diff==Vector3.zero?right:diff.normalized)*(1.04f-diff.magnitude)*.5f;
            hero.pos+=push; guard.pos-=push;
        }
    }
    void React(Fighter f,float dt){
        f.recoil=Mathf.Max(0,f.recoil-dt*6);
        f.pos+=f.knock*dt; f.knock*=Mathf.Exp(-17*dt);
    }
    void Turn(Fighter f,Vector3 dir,float dt){
        if(dir.sqrMagnitude>.001f) f.root.rotation=Quaternion.RotateTowards(f.root.rotation,Quaternion.LookRotation(dir),dt*(f==guard?430:1050));
    }
    void Walk(Fighter f,Vector3 v,float dt){
#if UNITY_EDITOR
        if(variableWalk&&f==hero){VariableStep(v,dt);return;}
#endif
        float acceleration=v==Vector3.zero?54:Vector3.Dot(v,f.velocity)<0?73:43;
        f.velocity=Vector3.MoveTowards(f.velocity,v,acceleration*dt);
        f.pos+=f.velocity*dt; f.step+=f.velocity.magnitude*dt*3.9f;
    }
    void Spend(Move move,int cost){
        combo=move==Move.Light?(chainTime>0&&combo<3?combo+1:1):0;
        chainTime=0;
        considered=false;
        responseTime=Range(.118f,.251f)+(common?.035f:0);
        if(IsSpell(move)) responseTime*=1-.32f*MagePressure;
        if(IsSpell(move)) castTarget=guard.pos+Vector3.up*1.5f;
        stamina-=cost; rest=.86f; hero.StartMove(move);
    }
    bool Safe=>hero.move==Move.Roll&&hero.age>=.04f&&hero.age<.32f;
    static float RushDistance(float age)=>3.75f*Ease((age-.29f)/.44f);
    static float Ease(float t)=>Mathf.SmoothStep(0,1,t);
    static float RollDistance(float t){
        float u=Mathf.Clamp01(t/.49f);
        return 2.88f*Ease(u*(1.45f-.45f*u));
    }
    void Tick(Fighter f,Fighter target,float dt){
        f.age+=dt;
        if(f==guard&&(f.move==Move.Block||f.move==Move.Sidestep)){
            FinishResponse(dt);
            return;
        }
        if(f.move==Move.Idle||f.move==Move.Block) return;
        if(f.move==Move.Stun){
            if(f==guard&&hero.move==Move.Execute) return;
            if(f.age>=(f==guard?1.85f:.84f)){
                f.posture=0; f.StartMove(Move.Idle);
            }
            return;
        }
        if(f.move==Move.Punish){Punish(dt);return;}
        if(f.move==Move.Execute){
            float step=Ease((f.age-.105f)/.27f)-Ease((f.age-dt-.105f)/.27f);
            f.pos+=f.root.forward*Mathf.Min(2.1f*step,Mathf.Max(0,Vector3.Distance(f.pos,target.pos)-1.72f));
            if(f.age>=PlayerContact&&!f.hit){
                f.hit=true;
                target.hp=0; Impact(f,target,f.root.forward);
                target.StartMove(Move.Hurt);
            }
            return;
        }
        if(IsSpell(f.move)){Cast(f);return;}
        if(f.move==Move.Roll){
            f.pos+=f.rollDir*(RollDistance(f.age)-RollDistance(f.age-dt));
            if(f.age>=.49f) f.StartMove(Move.Idle);
            return;
        }
        if(f.move==Move.Hurt){if(f.age>.29f) f.StartMove(Move.Idle); return;}
        bool boss=f==guard;
        Strike a=Stats(f);
        float t=f.age-a.wind;
#if UNITY_EDITOR
        if(pairAbsolute&&f==guard&&f.move==Move.Flurry){
            int ageTicks=repeatEnd-pairOrigin;
            int elapsedTicks=ageTicks-Mathf.RoundToInt(a.wind*ChronoSecond);
            f.age=ageTicks/(float)ChronoSecond;
            t=elapsedTicks/(float)ChronoSecond;
            if(elapsedTicks>=Mathf.RoundToInt((a.active+a.recovery)*ChronoSecond))t=Mathf.Max(t,a.active+a.recovery);
        }
#endif
        if(f.move==Move.Rush){
            float priorAge=f.age-dt;
            if(priorAge<.65f&&f.age>=.65f){
                float remaining=Mathf.Max(0,Vector3.Distance(f.pos,target.pos)-1.24f);
                float landingTravel=Mathf.Min(remaining,RushDistance(.65f)-RushDistance(priorAge));
                f.rushLanding=f.pos+f.root.forward*landingTravel;
            }
            float advance=RushDistance(f.age)-RushDistance(f.age-dt);
            f.pos+=f.root.forward*Mathf.Min(advance,Mathf.Max(0,Vector3.Distance(f.pos,target.pos)-1.24f));
        }
        if(f.momentum.sqrMagnitude>.001f){
            // Integrate the falling speed analytically so the step is frame-rate independent.
            float left=Mathf.Max(0,.13f-f.age);
            float prior=Mathf.Max(0,.13f-f.age+dt);
            f.pos+=f.momentum*((prior*prior-left*left)/.26f);
        }
        bool brawl=boss&&!common;
        if(brawl&&f.move!=Move.Rush){
            float lead=f.move==Move.Thrust?.31f:Mathf.Min(.213f,a.wind);
            float step=a.advance*(Ease(1+t/lead)-Ease(1+(t-dt)/lead));
            f.pos+=f.root.forward*Mathf.Min(step,Mathf.Max(0,Vector3.Distance(f.pos,target.pos)-1.39f));
        }
        if(brawl&&f.move==Move.Heavy&&t>=0&&t<dt){
            burstAge=0;groundHit=f.pos+f.root.forward*1.28f;
            shake=Mathf.Max(shake,.12f);
        }
        if(t>=0&&t-dt<a.active){
            float travel=brawl&&f.move!=Move.Rush?0:a.advance*(Ease(t/a.active)-Ease((t-dt)/a.active));
            Vector3 d=target.pos-f.pos;
            f.pos+=f.root.forward*Mathf.Min(travel,Mathf.Max(0,d.magnitude-1.06f));
            d=target.pos-f.pos;
#if UNITY_EDITOR
            if(encounter!=null&&brawl&&f.move==Move.Rush&&!f.hit)TraceActive(d,a);
#endif
            if(!f.hit&&d.magnitude<=a.reach&&Vector3.Dot(f.root.forward,d.normalized)>=a.cos&&(!brawl||FistContact())){
                f.hit=true;
#if UNITY_EDITOR
                if(boss&&encounter!=null)encounter.contact=f.move;
                if(boss&&variableProbe){variableContact=hero.pos;variableRemaining=parryTime;}
#endif
                if(boss&&(Safe||Deflect(d.normalized))) return;
                if(!boss&&measuring) contacts++;
                if(!boss&&EnemyDefense(d.normalized)) return;
                int damage=boss&&common?Mathf.RoundToInt(a.damage*.65f):a.damage;
                target.hp=Mathf.Max(0,target.hp-damage);
                Impact(f,target,d.normalized);
                if(target.hp==0) target.StartMove(Move.Hurt);
                else if(!Pressure(target,boss?IncomingPressure()*.65f:WeaponPressure(),false)&&boss)
                    target.StartMove(Move.Hurt);
                if(boss){ leftDown=false; pending=Move.Idle; combo=0; chainTime=0; }
            }
        }
        if(t>=a.active+a.recovery){
            if(f.move==Move.Flurry&&pulse<3){
                if(brawl)Pose(f);
                pulse++;
                Turn(f,target.pos-f.pos,.065f);
                f.StartMove(Move.Flurry);
                return;
            }
            if(f==hero&&f.move==Move.Light&&combo<3) chainTime=.34f;
            f.StartMove(Move.Idle);
            if(boss) PlanPause(false);
        }
    }
}
