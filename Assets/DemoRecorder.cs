using UnityEngine;
using System.Collections;
using System.IO;

public partial class Sanctuary {
    bool recording;
    bool fencing,portraitFilm;
    bool PortraitShot=>portraitFilm&&frame<150;
    void FilmPortrait(){
        float t=Ease(frame/149f);
        Vector3 target=hero.pos+Vector3.up*Mathf.Lerp(1.536f,.98f,t);
        Vector3 eye=target+Quaternion.Euler(0,9+76*t,0)*right*Mathf.Lerp(1.01f,3.07f,t)+Vector3.up*.12f;
        cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(target-eye));
        cam.fieldOfView=41;
    }
    void FilmSword(){
        Vector3 side=Vector3.Cross(Vector3.up,right);
        bool player=frame<184;
        var subject=player?hero:guard;
        Vector3 dir=player?right:-right;
        Vector3 look=subject.pos+dir*.74f+Vector3.up*(player||common?1.04f:1.35f);
        Vector3 eye=look+side*(common?3.2f:player?3.05f:3.94f)+dir*(frame<96?.65f:-.95f)+Vector3.up*.37f;
        cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(look-eye));
        cam.fieldOfView=57;
    }
    Vector3 FencingInput(){
        int n=frame;
        if(n==0||n==96||n==184||n==278||n==370||n==510){
            common=n>=370&&n<510;
            ResetFight();
            hero.pos=-right*1.13f;guard.pos=right*1.13f;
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
        for(frame=0;frame<(portraitFilm?840:690);frame++){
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
