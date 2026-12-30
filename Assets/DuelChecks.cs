using UnityEngine;
using System.Collections;

public partial class Sanctuary
{
    bool checking;
    IEnumerator Capture(string name){
        Pose(hero); Pose(guard);
        yield return new WaitForSeconds(.34f);
        var folder=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../Captures"));
        System.IO.Directory.CreateDirectory(folder);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder,name+".png"));
        yield return new WaitForSeconds(.23f);
    }
    bool CheckContact(){
        ResetFight();
        bool passed=true;
        foreach(var direction in new[]{right,forward,-right,-forward}){
        ResetFight();
        hero.StartMove(Move.Roll);
        hero.rollDir=direction;
        float minimum=10,maximum=0,socketError=0;
        float seamError=0;
        int contact=0;
        for(int j=1;j<=58;j++){
            hero.age=j/120f;
            Pose(hero);
            socketError=Mathf.Max(socketError,Vector3.Distance(skull.position,neck.TransformPoint(Vector3.up*.117f)));
            for(int k=0;k<NeckSides;k++){
                Vector3 collar=jacket.TransformPoint(ribs[ribs.Length-NeckSides-1+k]);
                Vector3 chin=skull.TransformPoint(jawLine[k]);
                seamError=Mathf.Max(seamError,Vector3.Distance(collar,throat.TransformPoint(neckPoints[k])));
                seamError=Mathf.Max(seamError,Vector3.Distance(chin,throat.TransformPoint(neckPoints[neckPoints.Length-NeckSides+k])));
            }
            if(j>=12&&j<=47){
                maximum=Mathf.Max(maximum,Mathf.Abs(lowestRoll));
                minimum=Mathf.Min(minimum,backGap);
                if(backGap<.02f)contact++;
            }
        }
        Debug.Log($"ROLL support={maximum:F4} backMin={minimum:F4} contactSamples={contact} neckError={socketError:F5} seam={seamError:F6}");
        passed&=seamError<.00001f&&socketError<.0001f&&maximum<.01f&&minimum<.02f&&contact>=2;
        }
        return passed;
    }
    bool CheckDrive(){
        common=false;ResetFight();
        float drift=0;
        Vector3 footStart=Vector3.zero;
        guard.velocity=guard.root.forward*2.12f;
        for(int j=0;j<=24;j++){
            float distance=.31f*j/24;
            guard.step=.5f*Mathf.PI+distance*3.9f;
            guard.pos=right*(2.65f-distance);
            Pose(guard);
            var heel=guard.feet[1].TransformPoint(V(0,-.245f,-.114f));
            if(j==0)footStart=heel;
            drift=Mathf.Max(drift,Vector3.Distance(heel,footStart));
        }
        ResetFight();BeginStrike(Move.Rush);
        float airGap=0,lowest=10,loading=0,rise=0;
        for(int j=1;j<=100;j++){
            guard.age=j*.01f;
            guard.pos=right*(2.65f-RushDistance(guard.age));
            Pose(guard);
            float contact=10;
            foreach(var foot in guard.feet){
                contact=Mathf.Min(contact,foot.TransformPoint(V(0,-.245f,-.114f)).y);
                contact=Mathf.Min(contact,foot.TransformPoint(V(0,-.245f,.204f)).y);
            }
            lowest=Mathf.Min(lowest,contact);
            if(j>=42&&j<=57)airGap=Mathf.Max(airGap,contact);
            float hip=guard.body.TransformPoint(Vector3.up*.84f).y;
            if(j==27)loading=hip;
            if(j==46)rise=hip-loading;
        }
        Debug.Log($"DRIVE drift={drift:F5} clearance={airGap:F3} minimum={lowest:F3} rise={rise:F3}");
        ResetFight();
        float slide=0;
        foreach(float distance in new[]{5.3f,3.86f}){
            ResetFight();hero.pos=-right*distance*.5f;guard.pos=right*distance*.5f;
            BeginStrike(Move.Rush);
            for(int j=1;j<=90;j++){
                AdvanceDuel(Vector3.zero,right,.01f);
                Pose(guard);
                var heel=guard.feet[0].TransformPoint(V(0,-.245f,-.114f));
                if(j==65)footStart=heel;
                if(j>65)slide=Mathf.Max(slide,Vector3.Distance(heel,footStart));
            }
        }
        Debug.Log($"RUSH landing drift={slide:F5}");
        ResetFight();
        return slide<.003f&&drift<.002f&&airGap>.08f&&lowest>-.01f&&rise>.15f;
    }
    bool CheckArmor(){
        float gap=0,turn=0,shoulderTravel=0;
        foreach(bool soldier in new[]{false,true}){
            common=soldier;ResetFight();
            foreach(float speed in new[]{2.12f,3.74f}){
                guard.velocity=guard.root.forward*speed;
                for(int j=0;j<64;j++){
                    guard.step=j*Mathf.PI/32;
                    Pose(guard);
                    turn=Mathf.Max(turn,Quaternion.Angle(armorHip.rotation,guard.body.rotation));
                    shoulderTravel=Mathf.Max(shoulderTravel,Mathf.Abs(guardShoulders[0].z));
                    for(int i=0;i<2;i++){
                        Vector3 ankle=guard.feet[i].TransformPoint(Vector3.down*.137f);
                        gap=Mathf.Max(gap,Vector3.Distance(ankle,greaves[i].TransformPoint(Vector3.down*.137f)));
                        gap=Mathf.Max(gap,Vector3.Distance(guard.thighs[i].position,greaves[i].TransformPoint(Vector3.up*.18f)));
                    }
                }
            }
        }
        common=false;ResetFight();
        Debug.Log($"ARMOR poses=256 gap={gap:F6} hips={turn:F2} shoulder={shoulderTravel:F3}");
        return gap<.0001f&&turn>4&&shoulderTravel>.01f;
    }
    bool CheckRun(){
        common=false;ResetFight();
        float clearance=10, counter=0,arc=0;
        for(int i=0;i<96;i++){
            hero.step=i*Mathf.PI/24;
            hero.velocity=4.6f*(i<48?right:forward);
            Pose(hero);
            clearance=Mathf.Min(clearance,hero.arm.TransformPoint(Vector3.forward*1.91f).y);
            if(i<48){
                var hand=hero.gloves[0].position-hero.gloves[1].position;
                counter+=Vector3.Dot(hand,right)*Mathf.Sin(hero.step)/48;
                arc=Mathf.Max(arc,Quaternion.Angle(hero.body.rotation,hipsRig.rotation));
            }
        }
        Debug.Log($"RUN clearance={clearance:F3} counter={counter:F3} torso={arc:F2}");
        return counter>.09f&&clearance>0&&arc>12;
    }
    bool CheckGrips(){
        float error=0,reach=0,alignment=1;
        int samples=0;
        foreach(bool soldier in new[]{false,true}){
            common=soldier;
            ResetFight();
            foreach(var fighter in new[]{hero,guard}){
                // An unarmed troll has independent fists. Validate those in CheckBrawl.
                if(fighter==guard&&!soldier)continue;
                var moves=fighter==hero?new[]{Move.Light,Move.Light,Move.Light,Move.Heavy}:new[]{Move.Heavy,Move.Thrust,Move.Flurry,Move.Rush};
                combo=0;
                foreach(var move in moves){
                    if(move==Move.Light)combo++;
                    for(pulse=0;pulse<(move==Move.Flurry?4:1);pulse++){
                        fighter.StartMove(move);
                        var timing=Stats(fighter);
                        for(int j=0;j<=80;j++){
                            fighter.age=j<=40?timing.wind*j/40:timing.wind+(timing.active+timing.recovery)*(j-40)/40;
                            Pose(fighter);
                            if(j==40)alignment=Mathf.Min(alignment,Vector3.Dot(fighter.arm.forward,fighter.root.forward));
                            for(int i=0;i<2;i++){
                                var hand=fighter.gloves[i];
                                error=Mathf.Max(error,Vector3.Distance(hand.position,fighter.arm.TransformPoint(Vector3.forward*(i==0?.168f:.365f))));
                                reach=Mathf.Max(reach,Vector3.Distance(hand.localPosition,Shoulder(fighter,i*2-1)));
                            }
                            samples++;
                        }
                        if(move!=Move.Flurry)break;
                    }
                }
            }
        }
        Debug.Log($"GRIP samples={samples} gap={error:F6} reach={reach:F4} alignment={alignment:F3}");
        return error<.001f&&reach<.68f&&alignment>.94f;
    }
    IEnumerator Check(){
        checking=true;
        yield return new WaitForSeconds(.7f);
        yield return Capture("preview");
        bool cameraOk=Vector3.Dot(cam.transform.forward,hero.root.forward)>.8f;
        hero.Face(-right);
        yield return Capture("cavaleiro");
        hero.Face(right);
        Material neutral=guard.blade.sharedMaterial;
        hero.pos=-right*1.4f; guard.pos=right*1.4f;
        guard.StartMove(Move.Heavy); guard.age=.61f;
        yield return Capture("corte");
        cameraOk &= neutral==guard.blade.sharedMaterial;
        guard.StartMove(Move.Thrust); guard.age=.43f;
        yield return Capture("estocada");
        cameraOk &= neutral==guard.blade.sharedMaterial;
        guard.StartMove(Move.Idle); hero.pos=-right;guard.pos=right;
        Spend(Move.Heavy,34); hero.age=.43f; Tick(hero,guard,.02f);
        bool ok=guard.hp==EnemyLife-43&&stamina==66&&freeze>.07f;
        sparkAge=.055f; UpdateSparks();
        yield return Capture("impacto");
        ResetFight();
        hero.pos=-right;guard.pos=right;
        Spend(Move.Light,18);Tick(hero,guard,.17f);Tick(hero,guard,.02f);
        ok &= guard.hp==EnemyLife-22&&stamina==82;
        ResetFight(); hero.pos=-right;guard.pos=right;
        hero.StartMove(Move.Roll); hero.age=.14f; guard.StartMove(Move.Heavy);
        guard.age=.81f; Tick(guard,hero,.02f);
        ok &= hero.hp==100&&guard.hit&&freeze==0;
        hero.StartMove(Move.Idle);guard.StartMove(Move.Heavy);guard.age=.81f;Tick(guard,hero,.02f);
        ok &= hero.hp==72;
        ResetFight(); Spend(Move.Roll,25); Vector3 origin=hero.pos;
        for(int i=0;i<50;i++) Tick(hero,guard,.01f);
        ok &= Mathf.Abs(Vector3.Distance(origin,hero.pos)-2.88f)<.01f && hero.move==Move.Idle;
        Debug.Log("CINZA contato e esquiva "+ok);
        ResetFight(); hero.pos=-right;guard.pos=right; delay=0;
        BeginStrike(Move.Heavy);
        ok &= guard.move==Move.Heavy;
        hero.pos=-right*4;
        for(int i=0;i<185;i++) Simulate(Vector3.zero,right,.01f);
        ok &= guard.move==Move.Idle;
        delay=0; hero.pos=-right*1.8f;guard.pos=right*1.8f;
        BeginStrike(Move.Thrust);
        Debug.Log("Sequencia "+guard.move+" "+ok);
        ok &= guard.move==Move.Thrust;
        for(int i=0;i<75;i++) Tick(guard,hero,.01f);
        Debug.Log("HP frontal "+hero.hp);
        ok &= hero.hp==80;
        ResetFight(); hero.pos=-right+forward*1.4f;guard.pos=right;
        guard.StartMove(Move.Thrust);
        for(int i=0;i<75;i++) Tick(guard,hero,.01f);
        ok &= hero.hp==100;
        Debug.Log("CINZA estocada "+ok);
        ResetFight(); Spend(Move.Light,18);hero.age=.39f;
        Queue(Move.Roll,forward);
        for(int i=0;i<16;i++) Simulate(Vector3.zero,right,.01f);
        ok &= hero.move==Move.Roll&&stamina==57&&Vector3.Dot(hero.rollDir,forward)>.99f&&Vector3.Dot(hero.pos+right*2.65f,forward)>.01f;
        ResetFight(); Spend(Move.Heavy,34); Queue(Move.Light,right);
        for(int i=0;i<110;i++) Simulate(Vector3.zero,right,.01f);
        ok &= hero.move==Move.Idle&&stamina<80;
        ResetFight(); Simulate(right,right,.01f);
        ok &= hero.velocity.magnitude>0&&hero.velocity.magnitude<1;
        for(int i=0;i<20;i++) Simulate(right,right,.01f);
        ok &= Mathf.Abs(hero.velocity.magnitude-4.6f)<.01f;
        for(int i=0;i<10;i++) Simulate(Vector3.zero,right,.01f);
        ok &= hero.velocity==Vector3.zero;
        Debug.Log("CINZA anteriores "+ok+" camera e lamina "+cameraOk);
        ok &= cameraOk;
        ResetFight(); hero.pos=-right; guard.pos=right; delay=10;
        for(int n=1;n<=3;n++){
            Queue(Move.Light,Vector3.zero);
            for(int frame=0;frame<90;frame++){
                freeze=0; Simulate(Vector3.zero,right,.01f);
                if(hero.move==Move.Light&&combo==n&&hero.hit) break;
            }
            Debug.Log("CINZA combo "+combo+" HP "+guard.hp);
            ok &= hero.hit&&combo==n&&guard.hp==EnemyLife-(n==1?22:n==2?44:80);
            if(n<3) for(int i=0;i<12;i++) Simulate(Vector3.zero,right,.01f);
        }
        ok &= stamina==46&&freeze>.09f;
        sparkAge=.052f; UpdateSparks();
        yield return Capture("finalizador");
        for(int i=0;i<100;i++) Simulate(Vector3.zero,right,.01f);
        Queue(Move.Light,right); Simulate(Vector3.zero,right,.01f);
        ok &= combo==1;
        ResetFight(); hero.StartMove(Move.Roll); hero.age=.19f;
        yield return Capture("esquiva");
        ResetFight(); delay=10;
        Queue(Move.Ice,right);
        for(int i=0;i<35;i++) Simulate(Vector3.zero,right,.01f);
        ShowMagic(); yield return Capture("gelo");
        bool spells=flight>0&&guard.hp==EnemyLife&&stamina==84;
        for(int i=0;i<45;i++) Simulate(Vector3.zero,right,.01f);
        spells &= flight<=0&&guard.hp==EnemyLife-18&&chill>0&&!Ready(Move.Ice);
        Queue(Move.Ice,right); Simulate(Vector3.zero,right,.01f);
        spells &= hero.move==Move.Idle;
        Queue(Move.RayCast,right);
        for(int i=0;i<38;i++) Simulate(Vector3.zero,right,.01f);
        ShowMagic(); yield return Capture("raio");
        spells &= guard.hp==EnemyLife-50&&beamLife>0&&!Ready(Move.RayCast)&&stamina==56;
        for(int i=0;i<450;i++) Simulate(Vector3.zero,right,.01f);
        spells &= guard.hp==EnemyLife-50&&Ready(Move.RayCast)&&Ready(Move.Ice)&&chill<=0;
        ResetFight(); locked=false; delay=10;
        Queue(Move.RayCast,forward);
        for(int i=0;i<80;i++) Simulate(Vector3.zero,forward,.01f);
        spells &= guard.hp==EnemyLife;
        ResetFight(); guard.pos=right; hero.pos=-right;
        Queue(Move.Ice,right); guard.StartMove(Move.Heavy); guard.age=.78f;
        for(int i=0;i<45;i++) Simulate(Vector3.zero,right,.01f);
        spells &= hero.hp==72&&flight==0&&Ready(Move.Ice);
        Debug.Log("CINZA magias "+spells);
        ResetFight(); hero.pos=-right*.8f; guard.pos=right*.8f;
        Queue(Move.Roll,forward);
        float peak=0;
        for(int i=0;i<48;i++){
            Simulate(Vector3.zero,right,.01f);
            Vector3 before=view; TrackTarget(.01f);
            peak=Mathf.Max(peak,Vector3.Angle(before,view)/.01f);
        }
        Debug.Log("CINZA giro em graus/s "+peak);
        ok &= spells&&peak>0&&peak<160;
        ok &= MeasureFeel();
        foreach(int fps in new[]{30,60,90,144}) ok &= FrameCheck(fps);
        foreach(int fps in new[]{30,60,90,144}) ok &= ControlCheck(fps);
        ok &= GuardCheck();
        yield return Capture("parry");
        ok &= PostureCheck();
        yield return Capture("postura");
        hero.pos=-right;guard.pos=right;Pressure(guard,100,false);guard.age=.34f;
        yield return Capture("execucao");
        common=true; ResetFight(); hero.posture=38; guard.posture=31; guard.hp=60;
        yield return Capture("comum");
        ok &= guard.hp<EnemyLife&&Pressure(guard,24,false);
        common=false;ResetFight();guard.StartMove(Move.Rush);guard.age=.52f;
        yield return Capture("investida");
        foreach(bool soldier in new[]{false,true}){
            common=soldier;
            ok &= HealthCheck();
            ok &= ReactionCheck();
        }
        common=false; ResetFight();hero.pos=-right;guard.pos=right;
        Spend(Move.Light,18); hero.age=.15f; Tick(hero,guard,.02f);
        yield return Capture("vida");
        ok &= TacticsCheck();
        ResetFight();hero.pos=-right*1.4f;guard.pos=right*1.4f;
        Pressure(hero,100,false);
        for(int i=0;i<48;i++) AdvanceDuel(Vector3.zero,right,.01f);
        yield return Capture("sentinela-execucao");
        for(int i=0;i<27;i++) AdvanceDuel(Vector3.zero,right,.01f);
        UpdateBurst(.07f); sparkAge=.06f;UpdateSparks();
        yield return Capture("sentinela-impacto");
        ok &= CheckAdaptation();
        ResetFight();hero.pos=-right*1.4f;guard.pos=right*1.4f;
        Pressure(guard,100,false);guard.age=.5f;Queue(Move.Light,right);
        for(int i=0;i<24;i++) AdvanceDuel(Vector3.zero,right,.01f);
        yield return Capture("execucao-preparo");
        for(int i=0;i<18;i++) AdvanceDuel(Vector3.zero,right,.01f);
        UpdateBurst(.064f); sparkAge=.07f;UpdateSparks();
        ok &= End&&ShowingFinish&&freeze>.08f;
        yield return Capture("execucao-impacto");
        for(int i=0;i<79;i++) FinishFall(.01f);
        UpdateBurst(.79f); sparkAge=1;UpdateSparks();
        yield return Capture("execucao-queda");
        for(int i=0;i<50;i++) FinishFall(.01f);
        ok &= End&&!ShowingFinish;
        ResetFight(); hero.hp=60;hero.pos=-right;guard.pos=right;
        Pressure(hero,100,false);
        for(int i=0;i<75;i++) AdvanceDuel(Vector3.zero,right,.01f);
        ok &= hero.hp==0&&ShowingFinish;
        for(int i=0;i<140;i++) FinishFall(.01f);
        ok &= !ShowingFinish;
        ok &= CheckGrips();
        ok &= CheckArmor();
        ok &= CheckTroll();
        ok &= CheckBrawl();
        ok &= CheckDrive();
        ok &= CheckRun();
        ok &= CheckContact();
        ok &= TrailCheck();
        Debug.Log("CINZA TEST "+ok); Application.Quit(ok?0:1);
    }

    bool CheckAdaptation(){
        ResetFight();
        bool pass=true;
        int baseRush=0,adaptedRush=0,baseDodge=0,adaptedDodge=0;
        for(int n=0;n<2;n++){
            ResetFight();
            if(n==1){
                for(int i=0;i<3;i++){
                    Spend(i==1?Move.RayCast:Move.Ice,0);
                    hero.age=Windup(hero.move);
                    Cast(hero);
                    pass &= MagePressure==i*.5f;
                    ForgetSpells(2.6f);
                }
            }
            hero.StartMove(Move.Ice);
            for(int i=0;i<100;i++){
                float sample=(i+.5f)/100;
                if(PickStrike(5,sample)==Move.Rush){
                    if(n==0) baseRush++; else adaptedRush++;
                }
                guard.StartMove(Move.Idle);
                ChooseResponse(hero.pos-guard.pos,sample);
                if(guard.move==Move.Sidestep){
                    if(n==0) baseDodge++; else adaptedDodge++;
                }
            }
        }
        pass &= adaptedRush>baseRush&&adaptedDodge==82&&baseDodge==43&&PursuitSpeed>3.7f;
        float before=Vector3.Distance(hero.pos,guard.pos);
        ChooseResponse(hero.pos-guard.pos,.1f);
        for(int i=0;i<40;i++) Tick(guard,hero,.01f);
        pass &= Vector3.Distance(hero.pos,guard.pos)<before;
        guard.StartMove(Move.Idle); chill=1;
        ChooseResponse(hero.pos-guard.pos,.01f);
        pass &= guard.move==Move.Idle;
        ForgetSpells(9);
        pass &= MagePressure==0&&DodgeChance==.43f;
        common=true;ResetFight();RememberSpell();RememberSpell();RememberSpell();
        pass &= MagePressure==0;
        common=false;
        var saved=tactics;
        foreach(Move spell in new[]{Move.Ice,Move.RayCast}){
            int baseline=0,trained=0;
            for(int i=1;i<=100;i++) for(int state=0;state<2;state++){
                tactics=new System.Random(i);
                ResetFight();delay=.34f;planGuard=false;
                if(state==1){RememberSpell();RememberSpell();RememberSpell();}
                Queue(spell,right);
                for(int step=0;step<96;step++) AdvanceDuel(Vector3.zero,right,.01f);
                if(guard.hp==EnemyLife){if(state==0) baseline++;else trained++;}
            }
            Debug.Log($"DODGE {spell} baseline={baseline} trained={trained}");
            pass &= trained>baseline;
        }
        tactics=saved;
        Debug.Log($"MAGIC AI pass={pass} rush={baseRush}/{adaptedRush} dodge={baseDodge}/{adaptedDodge}");
        return pass;
    }
    bool TacticsCheck(){
        ResetFight();
        int normal=0,danger=0,far=0,cautious=0,repeats=0;
        for(int i=0;i<1000;i++){
            float p=(i+.5f)/1000;
            hero.posture=guard.posture=0;lastStrike=Move.Idle;
            if(PickStrike(2,p)==Move.Flurry) normal++;
            if(PickStrike(5,p)==Move.Rush) far++;
            hero.posture=85;
            if(PickStrike(2,p)==Move.Flurry) danger++;
            hero.posture=0;guard.posture=85;
            if(PickStrike(2,p)==Move.Thrust) cautious++;
            guard.posture=0;lastStrike=Move.Flurry;
            if(PickStrike(2,p)==Move.Flurry) repeats++;
        }
        bool pass=danger>normal&&far>500&&cautious>300&&repeats<normal;
        Debug.Log($"TACTICS closeFlurry={normal} pressure={danger} farRush={far} cautiousThrust={cautious} repeat={repeats}");
        foreach(int fps in new[]{30,60,90,144}){
            foreach(int test in new[]{0,1,2,3,4}){
                ResetFight(); hero.pos=-right;guard.pos=right;hero.posture=90;
                PlanPause(false); pass &= delay<.4f;
                if(test==1) hero.hp=70;
                guard.StartMove(Move.Heavy);guard.age=.818f;
                MouseActions(false,false,false,true,.01f);
                AdvanceDuel(Vector3.zero,right,.01f);
                pass &= guard.move==Move.Punish&&hero.move==Move.Stun;
                bool rolled=false;
                for(int frame=0;frame<fps*1.42f;frame++){
                    if(!rolled&&test>=2&&hero.age>.425f){
                        Queue(Move.Roll,test==2?forward:test==3?-right:right);rolled=true;
                    }
                    AdvanceDuel(Vector3.zero,right,1f/fps);
                }
                int expected=test==0?20:test==1?0:100;
                pass &= hero.hp==expected&&hero.posture==0&&guard.hit;
                if(hero.hp!=expected) Debug.Log($"Punish fail {fps} {test} hp={hero.hp}");
            }
        }
        common=true;ResetFight();Pressure(hero,100,false);
        pass &= guard.move!=Move.Punish;
        common=false;ResetFight();Pressure(hero,100,false);
        for(int i=0;i<110;i++) AdvanceDuel(Vector3.zero,right,.01f);
        pass &= hero.hp==100&&guard.move==Move.Punish;
        Debug.Log("TACTICS execution "+pass);
        return pass;
    }
    bool HealthCheck(){
        ResetFight(); hero.pos=-right; guard.pos=right;
        bool pass=EnemyLife==(common?164:360)&&EnemyHealthRatio==1;
        int swings=0;
        // Let the enemy recover between hits so no posture break or execution can intervene.
        while(!End&&swings<20){
            hero.StartMove(Move.Light);
            hero.age=.15f; Tick(hero,guard,.02f);
            swings++;
            if(swings==1) pass &= EnemyHealthRatio>0&&EnemyHealthRatio<1&&guard.hp==EnemyLife-22;
            RecoverPosture(guard,12);
            pass &= guard.move!=Move.Stun;
        }
        pass &= guard.hp==0&&EnemyHealthRatio==0&&End&&swings==(common?8:17);
        foreach(bool ice in new[]{true,false}){
            ResetFight();
            guard.hp=1;
            pass &= EnemyHealthRatio>0;
            MagicHit(ice,right);
            pass &= End&&guard.hp==0&&guard.move==Move.Hurt;
        }
        ResetFight();guard.posture=40;guard.quiet=2;RecoverPosture(guard,1);
        pass &= Mathf.Abs(guard.posture-28.8f)<.01f;
        hero.posture=40;hero.StartMove(Move.Block);hero.quiet=2;RecoverPosture(hero,1);
        pass &= Mathf.Abs(hero.posture-16.8f)<.01f;
        Debug.Log($"HP max={EnemyLife} kills={pass} swordHits={swings}");
        return pass;
    }
    bool ReactionCheck(){
        bool pass=true;
        foreach(float chance in new[]{.01f,.29f,.95f}){
            ResetFight();hero.pos=-right;guard.pos=right;
            Spend(Move.Light,18);hero.age=.06f;
            ChooseResponse(hero.pos-guard.pos,chance);
            for(int i=0;i<14;i++) AdvanceDuel(Vector3.zero,right,.01f);
            if(chance<.08f) pass &= hero.posture==24&&guard.hp==EnemyLife;
            else if(chance<.34f) pass &= guard.posture==16&&guard.hp==EnemyLife;
            else pass &= guard.hp==EnemyLife-22;
        }
        foreach(Move spell in new[]{Move.Ice,Move.RayCast}){
            ResetFight();delay=10;Spend(spell,28);hero.age=.06f;
            ChooseResponse(hero.pos-guard.pos,.01f);
            for(int i=0;i<85;i++) AdvanceDuel(Vector3.zero,right,.01f);
            pass &= guard.hp==EnemyLife&&Vector3.Distance(guard.pos,right*2.65f)>1.8f;
        }
        Debug.Log($"AI max={EnemyLife} reactions={pass}");
        return pass;
    }
    bool ControlCheck(int fps){
        float dt=1f/fps;
        ResetFight(); delay=10; hero.pos=-right;guard.pos=right;
        for(int i=0;i<fps*2;i++){
            MouseActions(i==0,i<fps*1.67f,false,false,dt);
            AdvanceDuel(Vector3.zero,right,dt);
        }
        bool pass=guard.hp==EnemyLife-43;
        ResetFight(); delay=10;hero.pos=-right;guard.pos=right;
        for(int i=0;i<fps;i++){
            MouseActions(i==0,i<fps*.09f,false,false,dt);
            AdvanceDuel(Vector3.zero,right,dt);
        }
        pass &= guard.hp==EnemyLife-22;
        ResetFight();delay=10;Queue(Move.Roll,forward);
        float slowest=100;
        for(int i=0;i<fps*.65f;i++){
            Vector3 start=hero.pos;
            AdvanceDuel(forward,right,dt);
            if(i*dt>.32f) slowest=Mathf.Min(slowest,Vector3.Dot(hero.pos-start,forward)/dt);
        }
        Debug.Log($"CINZA buttons {fps} {pass} minExit={slowest:F2}");
        return pass&&slowest>2&&hero.velocity.magnitude>4.5f;
    }
    void StrikeDefense(float wait,int energy,bool behind,Move attack){
        ResetFight(); delay=10; hero.pos=-right;guard.pos=right;
        Vector3 facing=behind?-right:right;
        hero.Face(facing); stamina=energy; rest=2;
        MouseActions(false,false,true,true,.01f);
        for(int i=0;i<wait*100;i++) Simulate(Vector3.zero,facing,.01f);
        guard.StartMove(attack);guard.age=Stats(guard).wind-.005f;
        Simulate(Vector3.zero,facing,.01f);
    }
    bool GuardCheck(){
        StrikeDefense(.3f,100,false,Move.Heavy);
        bool pass=hero.hp==100&&stamina==100&&hero.posture==36&&guard.hit;
        StrikeDefense(.3f,100,false,Move.Thrust);
        pass &= hero.hp==100&&hero.posture==27;
        StrikeDefense(.3f,10,false,Move.Heavy);
        pass &= hero.move==Move.Block&&stamina==10;
        Pressure(hero,70,false);
        pass &= hero.move==Move.Stun;
        StrikeDefense(.05f,100,true,Move.Heavy);
        pass &= hero.hp==72;
        StrikeDefense(.08f,100,false,Move.Thrust);
        pass &= guard.posture>20&&hero.hp==100&&guard.move==Move.Thrust;
        StrikeDefense(.1f,100,false,Move.Heavy);
        pass &= guard.posture>29&&hero.hp==100&&stamina==100;
        sparkAge=.08f; UpdateSparks();
        Debug.Log("CINZA defesa "+pass);
        return pass;
    }
    bool PostureCheck(){
        ResetFight(); hero.posture=99;hero.StartMove(Move.Block);
        parryTime=.1f;guard.StartMove(Move.Heavy);
        bool pass=Deflect(-right)&&hero.move==Move.Block&&hero.posture==100;
        pass &= Deflect(-right)&&hero.move==Move.Stun;
        hero.age=.44f;Queue(Move.Roll,forward);
        Simulate(Vector3.zero,right,.01f);
        pass &= hero.move==Move.Roll&&hero.posture==0;
        ResetFight(); hero.pos=-right; guard.pos=right;delay=.25f;
        Spend(Move.Light,18); ChooseResponse(hero.pos-guard.pos,.45f); hero.age=.15f;Tick(hero,guard,.02f);
        pass &= guard.hp==EnemyLife&&guard.posture==16;
        ResetFight();MouseActions(false,false,true,true,.01f); UpdateDefense(.01f);
        MouseActions(false,false,true,true,.01f); UpdateDefense(.01f);
        pass &= parryTime<ParryWindow;
        ResetFight();hero.posture=80;hero.quiet=2;RecoverPosture(hero,.5f);
        float normal=80-hero.posture;
        hero.posture=80; hero.StartMove(Move.Block);RecoverPosture(hero,.5f);
        pass &= 80-hero.posture>normal;
        hero.posture=80;hero.hp=20;RecoverPosture(hero,.5f);
        pass &= 80-hero.posture<normal;
        ResetFight(); delay=0; BeginStrike(Move.Rush);
        for(int i=0;i<110;i++) AdvanceDuel(Vector3.zero,right,.01f);
        Debug.Log($"CINZA rush hp={hero.hp} {guard.move}");
        pass &= hero.hp==68;
        ResetFight(); guard.pos=right;hero.pos=-right;delay=0;BeginStrike(Move.Flurry);
        int count=0;
        for(int i=0;i<270;i++){
            int old=hero.hp;
            AdvanceDuel(Vector3.zero,right,.01f);
            if(hero.hp<old) count++;
        }
        Debug.Log($"CINZA flurry hits={count}");
        pass &= count==4;
        ResetFight();guard.pos=right;hero.pos=-right;delay=0;BeginStrike(Move.Flurry);
        for(int i=0;i<265;i++){
            if(guard.move==Move.Flurry&&Stats(guard).wind-guard.age<.06f&&!guard.hit&&parryTime<=0)
                MouseActions(false,false,true,true,.01f);
            AdvanceDuel(Vector3.zero,right,.01f);
        }
        Debug.Log($"CINZA flurry parry hp={hero.hp} posture={guard.posture}");
        pass &= hero.hp==100&&guard.posture>70;
        Pressure(guard,40,false);
        Queue(Move.Light,right);
        for(int i=0;i<45;i++) AdvanceDuel(Vector3.zero,right,.01f);
        pass &= guard.hp==0;
        ResetFight();guard.pos=right;hero.pos=-right;
        Pressure(guard,100,false);
        for(int i=0;i<200;i++) AdvanceDuel(Vector3.zero,right,.01f);
        pass &= guard.move!=Move.Stun&&guard.posture==0;
        ResetFight(); hero.posture=63;guard.posture=84;guard.hp=114;hero.hp=78;
        Debug.Log("CINZA postura "+pass);
        return pass;
    }
    bool FrameCheck(int fps){
        ResetFight(); delay=10; hero.pos=-right; guard.pos=right;
        Queue(Move.Light,right);
        int hits=0;
        float dt=1f/fps;
        for(int frame=0;frame<2*fps;frame++){
            int hp=guard.hp;
            AdvanceDuel(Vector3.zero,right,dt);
            Pose(hero); Pose(guard);
            if(guard.hp<hp){
                hits++;
                if(hits<3) Queue(Move.Light,right);
            }
        }
        bool passed=hits==3&&guard.hp==EnemyLife-80&&hero.move==Move.Idle;
        ResetFight(); delay=10;
        Vector3 origin=hero.pos;
        Queue(Move.Roll,forward);
        for(int frame=0;frame<fps;frame++){
            AdvanceDuel(Vector3.zero,right,dt);
            Pose(hero);
        }
        float distance=Vector3.Dot(hero.pos-origin,forward);
        Debug.Log($"CINZA {fps} fps hits={hits} lateral={distance:F3}");
        return passed&&Mathf.Abs(distance-2.88f)<.01f&&hero.move==Move.Idle;
    }
    bool MeasureFeel(){
        const float dt=1f/120;
        ResetFight(); delay=10;
        for(int i=0;i<30;i++) Simulate(right,right,dt);
        int reverse=0;
        while(Vector3.Dot(hero.velocity,right)>0&&reverse<60){
            Simulate(-right,right,dt); reverse++;
        }
        ResetFight(); delay=10;
        for(int i=0;i<30;i++) Simulate(right,right,dt);
        Vector3 start=hero.pos;
        Queue(Move.Light,right);
        for(int i=0;i<12;i++) Simulate(right,right,dt);
        float carry=Vector3.Distance(start,hero.pos);
        ResetFight(); delay=10; Pose(hero);
        Quaternion pose=hero.body.rotation;
        Queue(Move.Roll,-right);
        float peakTurn=0;
        for(int i=0;i<90;i++){
            Simulate(Vector3.zero,right,dt); Pose(hero);
            peakTurn=Mathf.Max(peakTurn,Quaternion.Angle(pose,hero.body.rotation));
            pose=hero.body.rotation;
        }
        ResetFight(); delay=10; hero.pos=-right; guard.pos=right;
        Queue(Move.Light,right);
        int hits=0; float elapsed=0;
        for(int i=0;i<360&&hits<3;i++){
            int hp=guard.hp; freeze=0;
            Simulate(Vector3.zero,right,dt); Pose(hero);
            if(guard.hp<hp){
                hits++; elapsed=(i+1)*dt;
                if(hits<3) Queue(Move.Light,right);
            }
        }
        Debug.Log($"FEEL reverseMs={reverse*dt*1000:F1} carry={carry:F3} peakDegrees={peakTurn:F1} hits={hits} time={elapsed:F3}");
        return reverse<=10&&carry>.15f&&carry<.4f&&hits==3&&peakTurn<25&&guard.hp==EnemyLife-80&&stamina==46;
    }
}
