using UnityEngine;

// Opt-in player driver. Uses the normal duel clock, movement and input handlers.
public partial class Sanctuary
{
    bool sparring,measuring;
    int tries,contacts,blocks,counters,attacks;
    float matchTime,decision,leftFor,rightFor;
    Vector3 moveInput;
    System.Random playerPlan;
    void StartPractice(int seed){
        tactics=new System.Random(seed);
        ResetFight();
        playerPlan=new System.Random(700+seed);
        decision=leftFor=rightFor=matchTime=0;
        moveInput=Vector3.zero;
        measuring=true;
    }
    Vector3 PracticeInput(float dt){
        matchTime+=dt; decision-=dt; leftFor-=dt; rightFor-=dt;
        bool left=false,defend=false;
        float range=Vector3.Distance(guard.pos,hero.pos);
        if(decision<=0){
            float roll=(float)playerPlan.NextDouble();
            decision=.29f+.32f*(float)playerPlan.NextDouble();
            moveInput=range>2.2f?view:range<1.48f?-view:Vector3.zero;
            if(CanExecute){left=true;leftFor=.07f;}
            else if(range>3.2f&&roll<.36f) Queue(Ready(Move.Ice)?Move.Ice:Move.RayCast,view);
            else if(range<3.2f){
                if(roll<.16f||stamina<18){defend=true; rightFor=.58f;}
                else if(roll<.25f){moveInput=viewRight;Queue(Move.Roll,moveInput);}
                else{left=true;leftFor=roll>.86f?.34f:.078f;}
            }
        }
        MouseActions(left,leftFor>0,defend,rightFor>0,dt);
        return moveInput;
    }
    void RunSeries(){
        for(int type=0;type<2;type++){
            common=type==1; tries=contacts=blocks=counters=attacks=0;
            int ended=0,wins=0;
            float seconds=0;
            for(int seed=1;seed<=160;seed++){
                StartPractice(seed);
                while(!End&&matchTime<90){
                    const float dt=1f/60;
                    TrackTarget(dt);
                    Vector3 walk=PracticeInput(dt);
                    AdvanceDuel(walk,guard.pos-hero.pos,dt);
                }
                seconds+=matchTime;
                if(End) ended++;
                if(guard.hp<=0) wins++;
            }
            Debug.Log($"SERIES common={common} ended={ended} wins={wins} time={seconds:F1} attacks={attacks} perMinute={60*attacks/seconds:F2} guards={tries} contacts={contacts} blocks={blocks} parries={counters} defended={100f*(blocks+counters)/Mathf.Max(contacts,1):F1}%");
        }
        measuring=false;
    }
}






