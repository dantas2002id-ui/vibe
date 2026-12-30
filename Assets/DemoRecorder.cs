using UnityEngine;
using System.Collections;
using System.IO;

public partial class Sanctuary {
    bool recording;
    bool fencing,portraitFilm,wardrobe,footwork;
    bool PortraitShot=>footwork||portraitFilm&&frame<150||wardrobe&&(frame<184||frame>=510);
    void FilmPortrait(){
        if(footwork||wardrobe&&frame>=510){
            float z=guard.root.localScale.x;
            var at=guard.pos+Vector3.up*(1.01f*z);
            if(wardrobe&&frame>=600)at+=guard.root.forward*.96f;
            if(footwork&&frame>=180)at+=guard.root.forward*(.73f*z);
            var profileEye=at+z*(3.37f*guard.root.right+1.19f*guard.root.forward+Vector3.up*.23f);
            cam.transform.SetPositionAndRotation(profileEye,Quaternion.LookRotation(at-profileEye));
            cam.fieldOfView=footwork&&frame>=180||wardrobe&&frame>=600?52:42;
            return;
        }
        if(wardrobe){
            var actor=guard;
            float blend=Ease(frame/183f);
            float scale=actor.root.localScale.x;
            var aim=actor.pos+Vector3.up*(scale*Mathf.Lerp(1.315f,1.02f,blend));
            var dir=Quaternion.Euler(0,Mathf.Lerp(-20,158,blend),0)*actor.root.forward;
            var cameraPoint=aim+scale*(dir*Mathf.Lerp(1.42f,3.08f,blend)+Vector3.up*.13f);
            cam.transform.SetPositionAndRotation(cameraPoint,Quaternion.LookRotation(aim-cameraPoint));
            cam.fieldOfView=41;
            return;
        }
        float t=Ease(frame/149f);
        Vector3 target=hero.pos+Vector3.up*Mathf.Lerp(natural?1.57f:1.536f,.98f,t);
        Vector3 eye=target+Quaternion.Euler(0,9+76*t,0)*right*Mathf.Lerp(natural?.76f:1.01f,3.07f,t)+Vector3.up*.12f;
        cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(target-eye));
        cam.fieldOfView=41;
    }
    void FilmSword(){
        Vector3 side=Vector3.Cross(Vector3.up,right);
        bool player=frame<184;
        var subject=player?hero:guard;
        Vector3 dir=player?right:-right;
        Vector3 look=subject.pos+dir*.74f+Vector3.up*(player||common?1.04f:1.35f);
        Vector3 eye=look+side*(common?3.2f:player?3.05f:4.42f)+dir*(frame<96?.65f:-.95f)+Vector3.up*.37f;
        cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(look-eye));
        cam.fieldOfView=57;
    }
    Vector3 FencingInput(){
        int n=frame;
        if(n==0||n==96||n==184||n==278||n==370||n==510){
            common=!wardrobe&&n>=370&&n<510;
            ResetFight();
            float gap=wardrobe&&n==278?1.78f:wardrobe&&n==370?1.01f:1.13f;
            hero.pos=-right*gap;guard.pos=right*gap;
            delay=10;
        }
        if(n==20||n==31||n==43)Queue(Move.Light,view);
        if(n==115)Queue(Move.Heavy,view);
        if(n==205)BeginStrike(Move.Heavy);
        if(n==295)BeginStrike(Move.Thrust);
        if(n==390)BeginStrike(Move.Flurry);
        if(n==510){StartPractice(101);sparring=true;}
        return Vector3.zero;
    }
    int frame;
    IEnumerator RecordDemo(){
        recording=true;
        portraitFilm=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-errante");
        fencing=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-sword");
        footwork=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-footwork");
        wardrobe=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-wardrobe");
        if(wardrobe)fencing=true;
        Time.captureFramerate=30;
        Application.runInBackground=true;
        Application.targetFrameRate=-1;
        tactics=new System.Random(113);
        ResetFight();
        trailFilm=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-trilha");
        if(trailFilm)EnterTrail(true);
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Temp/Film"));
        Directory.CreateDirectory(folder);
        var wait=new WaitForEndOfFrame();
        var image=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        for(frame=0;frame<(footwork?300:portraitFilm?840:wardrobe?774:690);frame++){
            yield return wait;
            image.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0,false);
            File.WriteAllBytes(Path.Combine(folder,frame.ToString("D4")+".jpg"),image.EncodeToJPG(94));
            if(frame%10==0)Debug.Log($"Demo {frame} {hero.move} {combo} {hero.hp} {guard.hp}");
        }
        Destroy(image);
        Debug.Log("Demo complete");
        Application.Quit();
    }
    Vector3 DemoInput(float dt){
        int n=frame;
        if(footwork){
            if(n==0||n==90||n==180||n==240){
                common=n==90;
                ResetFight();
                if(n<180){hero.pos=-right*4.7f;guard.pos=right*4.7f;delay=0;plannedStrike=Move.Heavy;planLife=4;}
                else {if(n==240){hero.pos=-right*1.93f;guard.pos=right*1.93f;} BeginStrike(Move.Rush);}
            }
            return Vector3.zero;
        }
        if(wardrobe&&n>=510){
            if(n==690){
                common=false;ResetFight();hero.pos=-right*1.48f;guard.pos=right*1.48f;
                Pressure(hero,100,false);
            }
            if(n==510||n==600){
                common=false;
                ResetFight();
                hero.pos=-right*4.7f;guard.pos=right*4.7f;
                delay=0;plannedStrike=Move.Heavy;planLife=4;
                if(n==600){hero.pos=-right*2.65f;guard.pos=right*2.65f;BeginStrike(Move.Rush);delay=6;}
            }
            return Vector3.zero;
        }
        if(wardrobe&&n<184){delay=5;return Vector3.zero;}
        if(portraitFilm){
            if(n<150){delay=5; return Vector3.zero;}
            if(n==150)ResetFight();
            n-=150;
        }
        if(fencing)return n<=510?FencingInput():PracticeInput(dt);
        if(n==360){StartPractice(101); sparring=true;}
        if(n>=360)return PracticeInput(dt);
        if(n==132||n==222)ResetFight();
        delay=5;
        if(n==57)Queue(Move.Roll,-viewRight);
        if(n==143||n==193)Queue(Move.Ice,view);
        if(n==171)Queue(Move.RayCast,view);
        if(n==243||n==253||n==265)Queue(Move.Light,view);
        if(n==306)Queue(Move.Heavy,view);
        if(n==331)Queue(Move.Roll,-view);
        if(n<14)return Vector3.zero;
        if(n<43)return (viewRight+view*.33f).normalized;
        if(n<57)return view;
        if(n<91)return -viewRight;
        if(n<109)return -view;
        if(n>=152&&n<170)return viewRight;
        if(n>=186&&n<193)return -viewRight;
        if(n>=224&&n<244||n>=293&&n<306)return view;
        return Vector3.zero;
    }
}
