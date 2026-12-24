using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public partial class Sanctuary
{
    Vector3 view,followVelocity;
    float turnVelocity,close,zoomVelocity;
    void ResetView(){
        followVelocity=Vector3.zero;
        turnVelocity=close=zoomVelocity=0;
    }
    void TrackTarget(float dt){
        Vector3 toEnemy=guard.pos-hero.pos;
        if(toEnemy.sqrMagnitude<.01f) return;
        float delta=Vector3.SignedAngle(view,toEnemy,Vector3.up);
        bool rolling=hero.move==Move.Roll;
        float turn=Mathf.SmoothDampAngle(0,delta,ref turnVelocity,rolling?.23f:.135f,rolling?145:255,dt);
        view=Quaternion.AngleAxis(turn,Vector3.up)*view;
    }
    Vector3 viewRight=>Vector3.Cross(Vector3.up,view);
    readonly List<Transform> scenery=new();
    void ReadView(Mouse mouse,float dt){
        Cursor.lockState=locked?CursorLockMode.None:CursorLockMode.Locked;
        if(locked){
            TrackTarget(dt);
        }else if(mouse!=null){
            turnVelocity=0;
            view=Quaternion.AngleAxis(mouse.delta.ReadValue().x*.16f,Vector3.up)*view;
        }
        view.Normalize();
    }
    void FollowCamera(){
        bool rolling=hero.move==Move.Roll;
        centerFollow=Vector3.SmoothDamp(centerFollow,hero.pos,ref followVelocity,rolling?.16f:.095f);
        Vector3 side=viewRight;
        float framing=locked?Ease((5.1f-Vector3.Distance(hero.pos,guard.pos))/3.6f):0;
        close=Mathf.SmoothDamp(close,framing,ref zoomVelocity,rolling?.36f:.22f);
        Vector3 eye=centerFollow-view*(4.15f-.72f*close)+Vector3.up*(3.05f+.86f*close)+side*(1.48f+1.96f*close);
        Vector3 focus=centerFollow+view*(2.7f-1.65f*close)+Vector3.up*(.86f+.28f*close)+side*(.58f-.46f*close);
        cam.fieldOfView=53;
        if(guard.move==Move.Punish){
            float reveal=Ease(guard.age/.42f)*(1-Ease((guard.age-.62f)/.75f));
            cam.fieldOfView+=11*reveal;
            focus+=Vector3.up*(.94f*reveal);
        }
        if(hero.move==Move.Execute){
            float closeup=Ease(hero.age/.33f)*(1-Ease((hero.age-.66f)/.53f));
            cam.fieldOfView-=5*closeup;
            Vector3 pivot=centerFollow+view*.76f+Vector3.up;
            eye=pivot+Quaternion.AngleAxis(-21*closeup,Vector3.up)*(eye-pivot);
            focus=Vector3.Lerp(focus,pivot,closeup*.9f);
        }
        if(burstAge<.38f){
            float impulse=Mathf.Exp(-burstAge*10);
            focus+=Vector3.up*(.22f*impulse*Mathf.Sin(burstAge*39));
            cam.fieldOfView+=3.4f*impulse;
        }
        cam.transform.SetPositionAndRotation(eye+side*(shake*Mathf.Sin(Time.time*105)),Quaternion.LookRotation(focus-eye));
        // Hide only scenery crossing the sightline, including when rolling against the rim.
        Vector3 line=hero.pos-eye; line.y=0;
        foreach(var item in scenery){
            Vector3 d=item.position-eye; d.y=0;
            float u=Vector3.Dot(d,line)/line.sqrMagnitude;
            bool show=u<-.28f||u>1.03f||(d-line*u).sqrMagnitude>2.56f;
            if(item.gameObject.activeSelf!=show) item.gameObject.SetActive(show);
        }
    }
}












