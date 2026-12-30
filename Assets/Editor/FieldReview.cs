using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Opt-in preview. No persistent scene edits or build-list changes.
[InitializeOnLoad, Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public sealed class FieldReview : EditorWindow {
    const string Key="Cinza.FieldReview.";
    const string Path="Assets/FieldLab/Field.unity";
    static FieldMotion actor;
    static float initialSpeed;
    static bool running, finished;
    static int Variant=>SessionState.GetInt(Key+"variant",0);
    static bool FeetView=>SessionState.GetBool(Key+"close",false);
    static bool Slow=>SessionState.GetBool(Key+"slow",false);
    static bool Test=>SessionState.GetBool(Key+"test",false);
    static bool Landing=>Variant>=4&&Variant<=7||Variant==9||Variant==10;
    static bool Reverse=>SessionState.GetBool(Key+"reverse",false);
    static int StopAt=>SessionState.GetInt(Key+"stop",0);
    static readonly string[] stops={"Sem pausa","Giro · 5,07 s","Degrau · 5,63 s","Retomada · 9,50 s","Inversão · 3,06 s","Troca de apoio · 7,82 s"};
    static readonly float[] marks={12,5.07f,5.63f,9.5f,3.06f,7.82f};
    static bool stoppedOnce,priorLanding;
    static FieldReview(){
        EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged+=state=>{
            if(state==PlayModeStateChange.ExitingPlayMode){
                if(running)Time.timeScale=initialSpeed;
                running=finished=false;
                actor=null;
                SessionState.SetBool(Key+"active",false);
                SessionState.SetBool(Key+"test",false);
            }
        };
    }
    [MenuItem("Cinza/Comparar movimento")]
    static void Open()=>GetWindow<FieldReview>("Passada");
    static void StartRoute(int variant){
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        if(SceneManager.GetActiveScene().path!=Path){
            for(int i=0;i<SceneManager.sceneCount;i++){
                if(!SceneManager.GetSceneAt(i).isDirty)continue;
                EditorUtility.DisplayDialog("Passada","Salve as cenas abertas antes de trocar para o laboratório.","OK");
                return;
            }
            EditorSceneManager.OpenScene(Path);
        }
        SessionState.SetInt(Key+"variant",variant);
        SessionState.SetBool(Key+"active",true);
        EditorApplication.EnterPlaymode();
    }
    void OnGUI(){
        GUILayout.Label("Trilha de movimento",EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Abre Field.unity no lugar da cena atual. Use a aba Game para assistir. Rotas de 12 s ou controle livre. No modo livre, use WASD na aba Game, Shift para correr e Espaço para manter a direção do olhar.",MessageType.Info);
        using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode)){
            if(GUILayout.Button("Explorar a trilha · controle livre"))StartRoute(3);
            if(GUILayout.Button("Controle sem correção de apoio"))StartRoute(0);
            if(GUILayout.Button("Apoio ajustado"))StartRoute(1);
            if(GUILayout.Button("Apoio ajustado · lado oposto"))StartRoute(2);
            EditorGUILayout.Space();
            GUILayout.Label("Viradas e pouso · 12 s",EditorStyles.boldLabel);
            SessionState.SetBool(Key+"reverse",EditorGUILayout.Toggle("Inverter esquerda e direita",Reverse));
            SessionState.SetInt(Key+"stop",EditorGUILayout.Popup("Pausar no trecho",StopAt,stops));
            if(GUILayout.Button("A · Referência de apoio"))StartRoute(4);
            if(GUILayout.Button("B · Folga no pouso"))StartRoute(5);
            if(GUILayout.Button("C · Avanço na descida"))StartRoute(6);
            if(GUILayout.Button("D · Nova trilha com ajuste do quadril"))StartRoute(7);
            if(GUILayout.Button("Explorar livremente com ajuste do quadril"))StartRoute(8);
            GUILayout.Label("Zigue-zague · 12 s",EditorStyles.boldLabel);
            if(GUILayout.Button("E · Referência com ajuste do quadril"))StartRoute(9);
            if(GUILayout.Button("F · Correção de trajetória dos pés"))StartRoute(10);
            if(GUILayout.Button("Explorar com correção dos pés"))StartRoute(11);
        }
        bool close=EditorGUILayout.Toggle("Foco nos pés",FeetView);
        bool slow=EditorGUILayout.Toggle("Velocidade de 25%",Slow);
        if(close!=FeetView)SessionState.SetBool(Key+"close",close);
        if(slow!=Slow)SessionState.SetBool(Key+"slow",slow);
        if(!running||!actor)return;
        GUILayout.Label($"{actor.elapsed:0.00} s   {actor.phase}");
        if(GUILayout.Button(EditorApplication.isPaused?"Continuar":"Pausar"))EditorApplication.isPaused=!EditorApplication.isPaused;
        if(EditorApplication.isPaused && GUILayout.Button("Avançar um quadro"))EditorApplication.Step();
        if(GUILayout.Button("Encerrar prévia"))EditorApplication.ExitPlaymode();
    }
    void OnInspectorUpdate(){if(running)Repaint();}
    static void Tick(){
        if(!SessionState.GetBool(Key+"active",false)||!Application.isPlaying||EditorApplication.isPaused)return;
        if(!running){
            actor=Object.FindAnyObjectByType<FieldMotion>();
            if(!actor || actor.elapsed<=0)return;
            initialSpeed=Time.timeScale;
            running=true;
            actor.interpolateReview=true;
            actor.balanceTrial=Variant!=0;
            stoppedOnce=priorLanding=false;
            if(Landing||Variant==8||Variant==11){
                actor.zigzag=Variant==9||Variant==10;
                actor.corridorStudy=Variant>=10?15:0;
                actor.reserveTrial=Variant>=7;
                actor.unseenRoute=Variant==7;
                actor.PreviewLanding(Variant==5,Reverse,Variant>=6);
                if(Variant==8||Variant==11){actor.driveTest=false;actor.reverseInput=false;}
            }
            else if(Variant==3)actor.BeginFreeReview(Test);
            else{
                actor.LoadDuelRoute(Variant==2);
                if(actor.balanceTrial)actor.PrepareOnline();
            }
        }
        if(!actor)return;
        Time.timeScale=Slow?.25f:initialSpeed;
        actor.reviewFeet=FeetView;
        if(Landing&&!Test&&!stoppedOnce&&StopAt>0&&actor.elapsed>=marks[StopAt]){
            stoppedOnce=true;
            EditorApplication.isPaused=true;
            return;
        }
        if(Test){
            Time.captureFramerate=60;
            if(Landing){
                if(!priorLanding&&actor.elapsed>=(Variant>=9?3.06f:5.63f)){
                    FieldSlip.Capture(actor.cam,6300+Variant);
                    priorLanding=true;
                }
                if(!stoppedOnce&&actor.elapsed>=(Variant>=9?7.82f:5.65f)){
                    FieldSlip.Capture(actor.cam,6500+Variant);
                    stoppedOnce=true;
                }
                if(actor.elapsed<12)return;
                bool valid=actor.topReached>9&&actor.returnZ<0&&actor.heldHeading&&actor.checks>1200
                    &&actor.alternateRoute&&actor.marginTrial&&actor.landingTrial==(Variant>=5)&&actor.coastTrial==(Variant>=6)&&actor.reserveTrial==(Variant>=7)
                    &&actor.zigzag==(Variant>=9)&&actor.corridorStudy==(Variant==10?15:0)
                    &&priorLanding&&stoppedOnce&&actor.reverseInput==Reverse;
                Debug.Log($"LANDING {(valid?"PASS":"FAIL")} v{Variant} {actor.checks} {actor.topReached} {actor.returnZ}");
                EditorApplication.Exit(valid?0:1);
                return;
            }
            if(Variant==3){
                if(actor.elapsed<12)return;
                bool passed=actor.heldHeading&&actor.topReached>10&&actor.returnZ<0&&actor.checks>1200;
                Debug.Log($"FREE {(passed?"PASS":"FAIL")} {actor.checks} {actor.topReached} {actor.returnZ}");
                EditorApplication.Exit(passed?0:1);
                return;
            }
            if(actor.elapsed<6.1f)return;
            if((Variant!=0&&actor.checks<500)||!actor.reviewFeet||actor.phase!="cross"||!float.IsFinite(actor.transform.position.sqrMagnitude)){
                Debug.LogError($"REVIEW FAIL {actor.checks} {actor.phase}");
                EditorApplication.Exit(1);
                return;
            }
            FieldSlip.Capture(actor.cam,6100+Variant);
            Debug.Log($"REVIEW PASS v{Variant} {actor.checks} {actor.phase}");
            EditorApplication.Exit(0);
            return;
        }
        if(Variant!=3&&Variant!=8&&Variant!=11&&!finished&&actor.elapsed>=12){finished=true;EditorApplication.isPaused=true;}
    }
    public static void CheckFree()=>RunTest(3);
    public static void CheckReference()=>RunTest(4);
    public static void CheckLanding()=>RunTest(5);
    public static void CheckCoast()=>RunTest(6);
    public static void CheckBudget()=>RunTest(10);
    public static void CheckZigzag()=>RunTest(9);
    public static void CheckReserve()=>RunTest(7);
    public static void Check()=>RunTest(1);
    public static void CheckBase()=>RunTest(0);
    public static void CheckSlow()=>RunTest(2);
    static void RunTest(int variant){
        if(!Application.isBatchMode)return;
        if(variant>=9)SessionState.SetBool(Key+"reverse",true);
        SessionState.SetBool(Key+"close",variant!=3);
        SessionState.SetBool(Key+"slow",variant==2);
        SessionState.SetBool(Key+"test",true);
        StartRoute(variant);
    }
}
