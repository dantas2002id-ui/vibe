using UnityEditor;
using UnityEngine;

// Run each measurement in a fresh Play session. Persist only the job index.
[InitializeOnLoad]
public static class FieldSeries {
    const string Key="Cinza.FieldSeries";
    static readonly string[] cli=System.Environment.GetCommandLineArgs();
    static int Index=>SessionState.GetInt(Key,-1);
    static bool Active=>Application.isBatchMode&&Index>=0;
    public static bool BudgetBack=>System.Array.IndexOf(cli,"-cinzaBudgetBack")>=0;
    public static bool TravelBudget=>System.Array.IndexOf(cli,"-cinzaTravelBudget")>=0;
    public static bool Exchange=>TravelBudget||System.Array.IndexOf(cli,"-cinzaExchange")>=0;
    public static bool FlexBoot=>Exchange||System.Array.IndexOf(cli,"-cinzaFlexBoot")>=0;
    public static bool KneePhase=>System.Array.IndexOf(cli,"-cinzaKneePhase")>=0;
    public static bool Zigzag=>KneePhase||FlexBoot||System.Array.IndexOf(cli,"-cinzaZigzag")>=0;
    public static bool ActualBoot=>System.Array.IndexOf(cli,"-cinzaActualBoot")>=0;
    public static bool PassBoot=>ActualBoot||System.Array.IndexOf(cli,"-cinzaPassBoot")>=0;
    public static bool BootAxis=>BudgetBack||Zigzag||PassBoot||System.Array.IndexOf(cli,"-cinzaBootAxis")>=0;
    public static bool MeshCheck=>System.Array.IndexOf(cli,"-cinzaMeshCheck")>=0;
    public static bool Footprint=>System.Array.IndexOf(cli,"-cinzaFootprint")>=0;
    public static bool Corridor=>Footprint||System.Array.IndexOf(cli,"-cinzaCorridor")>=0;
    public static bool TurnRate=>System.Array.IndexOf(cli,"-cinzaTurnRate")>=0;
    public static bool Switchback=>BootAxis||MeshCheck||Corridor||TurnRate||System.Array.IndexOf(cli,"-cinzaSwitchback")>=0;
    static readonly bool hip=System.Array.IndexOf(cli,"-cinzaReachStudy")>=0;
    public static bool Validation=>Active&&(hip||System.Array.IndexOf(cli,"-cinzaValidation")>=0);
    static readonly bool timing=System.Array.IndexOf(cli,"-cinzaTiming")>=0;
    static readonly bool refine=System.Array.IndexOf(cli,"-cinzaRefine")>=0;
    static readonly string[] cases=SelectStudies();
    static string[] SelectStudies(){
        if(BudgetBack)return new[]{"Budget"};
        if(TravelBudget)return new[]{"Budget","Clear"};
        if(Exchange)return new[]{"Joint","Floor"};
        if(FlexBoot)return new[]{"Flex","Guarded"};
        if(KneePhase)return new[]{"Reserve","Budget"};
        if(Zigzag)return new[]{"Reserve","Damped"};
        if(ActualBoot)return new[]{"Actual","Damped"};
        if(PassBoot)return new[]{"Tangent","Bounded"};
        if(BootAxis)return new[]{"LandingAxis","SwingAxis"};
        if(MeshCheck)return new[]{"Reserve"};
        if(Footprint)return new[]{"Footprint","Transit"};
        if(Corridor)return new[]{"Lane","Radius"};
        if(TurnRate)return new[]{"Inertia","Limit"};
        if(Switchback)return new[]{"Reserve","Coast"};
        if(hip)return new[]{"Reserve","Project"};
        if(System.Array.IndexOf(cli,"-cinzaValidation")>=0)return new[]{"Margin","Coast"};
        if(timing)return new[]{"Target","Soft","Quiet"};
        if(refine)return new[]{"Coast","Fixed","Feather"};
        return new[]{"Margin","Ramp"};
    }
    public static int BootMode=>!Active?0:Study switch{
        "Lane"=>1,"Radius"=>2,"Footprint"=>3,"Transit"=>4,
        "LandingAxis"=>5,"SwingAxis"=>6,"Tangent"=>7,"Bounded"=>8,
        "Actual"=>9,"Damped"=>10,"Flex"=>11,"Guarded"=>12,
        "Joint"=>13,"Floor"=>14,"Budget"=>15,"Clear"=>16,_=>0
    };
    static readonly string[] paths={"Alternate","ReverseInput"};
    static readonly int[] rates={60,30,120};
    static int Total=>rates.Length*cases.Length*paths.Length;
    static string Route=>paths[Index/(rates.Length*cases.Length)];
    static string Study=>cases[Index/rates.Length%cases.Length];
    static int Rate=>rates[Index%rates.Length];
    public static string Subfolder=>Active?(KneePhase?"KneePhase/"+Study+"/":Zigzag?"Zigzag/"+Study+"/":BootAxis?"Corridor/"+Study+"/":MeshCheck?"MeshCheck/":Corridor?"Corridor/"+Study+"/":TurnRate?"TurnRate/"+Study+"/":Switchback?"Switchback/":hip?"ReachStudy/":Validation?"Validation/":timing?"Timing/":refine?"Refine/":"SeriesCheck/"):"";
    public static bool Has(string flag){
        if(!Active)return System.Array.IndexOf(cli,flag)>=0;
        return flag=="-cinza"+Route||flag=="-cinza"+Study;
    }
    static FieldSeries(){
        EditorApplication.playModeStateChanged+=state=>{
            if(!Active||state!=PlayModeStateChange.EnteredEditMode)return;
            EditorApplication.delayCall+=Next;
        };
    }
    public static void Run(){
        if(!Application.isBatchMode||EditorApplication.isPlayingOrWillChangePlaymode)return;
        SessionState.SetInt(Key,0);
        Next();
    }
    static void Next(){
        if(!Active)return;
        try{
            if(Index==Total){
                Debug.Log($"SERIES PASS {Total}");
                SessionState.SetInt(Key,-1);
                EditorApplication.Exit(0);
                return;
            }
            Debug.Log($"SERIES RUN {Route} {Study} {Rate}");
            if(Rate==30)FieldSlip.FreeLow();
            else if(Rate==120)FieldSlip.FreeHigh();
            else FieldSlip.Free();
        }catch(System.Exception e){
            Debug.LogException(e);
            SessionState.SetInt(Key,-1);
            EditorApplication.Exit(1);
        }
    }
    public static bool Finish(){
        if(!Active)return false;
        SessionState.SetInt(Key,Index+1);
        Time.captureFramerate=0;
        EditorApplication.ExitPlaymode();
        return true;
    }
}
