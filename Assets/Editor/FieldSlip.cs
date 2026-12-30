using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using System.Linq;
[InitializeOnLoad]
public static class FieldSlip {
    const string Key="Cinza.FieldSlip";
    static readonly List<string> output=new();
    static readonly List<string> legs=new();
    static readonly List<string> clearance=new();
    static readonly List<string> aims=new(){"time,phase,shoe,targetX,targetY,targetZ,hipX,hipY,hipZ,legLength,hipToTarget,ankleError,pelvis,inputX,inputY,baseX,baseY,lateralX,loadX,loadY"};
    // Positive gaps certify separation. Nonpositive bounds are inconclusive.
    static float Separation(Vector3[] left,Vector3[] right){
        float best=float.NegativeInfinity;
        void Axis(Vector3 v){
            float lo=float.PositiveInfinity,hi=float.NegativeInfinity;
            float lo2=lo,hi2=hi;
            foreach(var p in left){float d=Vector3.Dot(p,v);lo=Mathf.Min(lo,d);hi=Mathf.Max(hi,d);}
            foreach(var p in right){float d=Vector3.Dot(p,v);lo2=Mathf.Min(lo2,d);hi2=Mathf.Max(hi2,d);}
            best=Mathf.Max(best,Mathf.Max(lo2-hi,lo-hi2));
        }
        Axis(Vector3.up);
        for(int i=0;i<36;i++){
            float a=i*Mathf.PI/36;
            Axis(new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)));
        }
        // Refine a near miss with oblique axes from the closest point of
        // the Minkowski difference. Only accept actual projected gaps.
        if(best<=0){
            Vector3 v=left[0]-right[0];
            for(int n=0;n<48 && v.sqrMagnitude>1e-12f;n++){
                Vector3 axis=v.normalized;
                Vector3 a=left[0],b=right[0];
                foreach(var p in left)if(Vector3.Dot(p-a,axis)<0)a=p;
                foreach(var p in right)if(Vector3.Dot(p-b,axis)>0)b=p;
                Vector3 w=a-b;
                best=Mathf.Max(best,Vector3.Dot(w,axis));
                if(best>.0001f)break;
                Vector3 d=w-v;
                if(d.sqrMagnitude<1e-14f)break;
                v+=d*Mathf.Clamp01(-Vector3.Dot(v,d)/d.sqrMagnitude);
            }
        }
        return best;
    }
    static SkinnedMeshRenderer[] shoes,boots;
    static Vector3[][] lastPair;
    static Vector3[][] Midpoint(Vector3[][] a,Vector3[][] b){
        var mid=new Vector3[2][];
        for(int j=0;j<2;j++){
            mid[j]=new Vector3[a[j].Length];
            for(int i=0;i<mid[j].Length;i++)mid[j][i]=(a[j][i]+b[j][i])*.5f;
        }
        return mid;
    }
    // A separating plane for the union of both endpoints also separates all
    // linearly interpolated vertices. Subdivide when that test is inconclusive.
    static float Swept(Vector3[][] a,Vector3[][] b,int depth){
        float gap=Separation(a[0].Concat(b[0]).ToArray(),a[1].Concat(b[1]).ToArray());
        if(gap>0||depth==0)return gap;
        var m=Midpoint(a,b);
        return Mathf.Min(Swept(a,m,depth-1),Swept(m,b,depth-1));
    }
    static Mesh mesh;
    static Vector3[][] previous;
    static float last;
    static bool[][] contact=new bool[2][];
    static FieldSlip(){EditorApplication.update+=Sample;}
    public static void Low(){SessionState.SetBool(Key+".online",true);Start(30);}
    public static void High(){SessionState.SetBool(Key+".online",true);Start(120);}
    public static void Online(){SessionState.SetBool(Key+".online",true);Start();}
    public static void Plan(){SessionState.SetBool(Key+".online",false);SessionState.SetBool(Key+".plan",true);Start();}
    public static void Run(){SessionState.SetBool(Key+".online",false);SessionState.SetBool(Key+".plan",false);Start();}
    public static void Control(){SessionState.SetBool(Key+".online",false);SessionState.SetBool(Key+".plan",false);Start(60,true);}
    public static void Duel(){SessionState.SetBool(Key+".online",true);Start(60,true);}
    public static void FreeLow(){SessionState.SetBool(Key+".online",true);Start(30,false,true,false,true);}
    public static void Free(){SessionState.SetBool(Key+".online",true);Start(60,false,true,false,true);}
    public static void FreeHigh(){SessionState.SetBool(Key+".online",true);Start(120,false,true,false,true);}
    public static void TerrainLow(){SessionState.SetBool(Key+".online",true);Start(30,false,true);}
    public static void Terrain(){SessionState.SetBool(Key+".online",true);Start(60,false,true);}
    public static void TerrainHigh(){SessionState.SetBool(Key+".online",true);Start(120,false,true);}
    public static void BalanceLow(){SessionState.SetBool(Key+".online",true);Start(30,true,true);}
    public static void BalanceHigh(){SessionState.SetBool(Key+".online",true);Start(120,true,true);}
    public static void Balance(){SessionState.SetBool(Key+".online",true);Start(60,true,true);}
    public static void MirrorLow(){SessionState.SetBool(Key+".online",true);Start(30,true,true,true);}
    public static void Mirror(){SessionState.SetBool(Key+".online",true);Start(60,true,true,true);}
    public static void MirrorHigh(){SessionState.SetBool(Key+".online",true);Start(120,true,true,true);}
    static void Start(int hz=60,bool duel=false,bool balance=false,bool mirror=false,bool free=false){
        output.Clear();clearance.Clear();legs.Clear();
        if(aims.Count>1)aims.RemoveRange(1,aims.Count-1);
        previous=lastPair=null;contact=new bool[2][];
        mesh=null;last=0;
        SessionState.SetBool(Key+".free",free);
        SessionState.SetBool(Key+".mirror",mirror);
        SessionState.SetBool(Key+".balance",balance);
        SessionState.SetBool(Key+".duel",duel);
        EditorSceneManager.OpenScene("Assets/FieldLab/Field.unity");
        SessionState.SetInt(Key,hz);EditorApplication.EnterPlaymode();
    }
    internal static void Capture(Camera cam,int n){
        var tex=RenderTexture.GetTemporary(448,448,24);
        var saved=RenderTexture.active;
        var target=cam.targetTexture;
        var image=new Texture2D(448,448,TextureFormat.RGB24,false);
        try{
            cam.targetTexture=tex;cam.Render();RenderTexture.active=tex;
            image.ReadPixels(new Rect(0,0,448,448),0,0);image.Apply();
            File.WriteAllBytes("Logs/Support"+n+".png",image.EncodeToPNG());
        }finally{
            cam.targetTexture=target;RenderTexture.active=saved;
            Object.Destroy(image);RenderTexture.ReleaseTemporary(tex);
        }
    }
    static void Sample(){
        bool balance=SessionState.GetBool(Key+".balance",false);
        bool duel=SessionState.GetBool(Key+".duel",false);
        int hz=SessionState.GetInt(Key,0);
        if(hz==0||!Application.isPlaying)return;
        try{
            bool reverseInput=FieldSeries.Has("-cinzaReverseInput");
            bool alternate=reverseInput||FieldSeries.Has("-cinzaAlternate");
            bool window=FieldSeries.Has("-cinzaWindow");
            bool feather=FieldSeries.Has("-cinzaFeather");
            bool fixedAim=feather||FieldSeries.Has("-cinzaFixed");
            bool quiet=FieldSeries.Has("-cinzaQuiet");
            bool soft=quiet||FieldSeries.Has("-cinzaSoft");
            bool targetTrial=soft||FieldSeries.Has("-cinzaTarget");
            bool project=FieldSeries.Has("-cinzaProject");
            bool reserve=FieldSeries.BootAxis||FieldSeries.Corridor||FieldSeries.TurnRate||FieldSeries.Has("-cinzaReserve");
            bool coast=project||reserve||targetTrial||fixedAim||FieldSeries.Has("-cinzaCoast");
            bool ramp=coast||FieldSeries.Has("-cinzaRamp");
            bool plant=ramp||FieldSeries.Has("-cinzaPlant");
            bool toe=plant||FieldSeries.Has("-cinzaToe");
            bool landing=toe||window||FieldSeries.Has("-cinzaLanding");
            bool blend=landing||FieldSeries.Has("-cinzaBlend");
            bool margin=blend||FieldSeries.Has("-cinzaMargin");
            bool curve=margin||FieldSeries.Has("-cinzaCurve");
            bool sweep=curve||FieldSeries.Has("-cinzaSweep");
            bool guide=sweep||FieldSeries.Has("-cinzaGuide");
            bool pivot=guide||FieldSeries.Has("-cinzaPivot");
            bool lane=pivot||FieldSeries.Has("-cinzaLane");
            bool edgeTest=lane||FieldSeries.Has("-cinzaEdge");
            bool arc=FieldSeries.Has("-cinzaArc");
            bool settle=FieldSeries.Has("-cinzaSettle");
            bool descent=FieldSeries.Has("-cinzaDescent");
            bool free=SessionState.GetBool(Key+".free",false);
            bool mirror=SessionState.GetBool(Key+".mirror",false);
            Time.captureFramerate=hz;
            var actor=Object.FindAnyObjectByType<FieldMotion>();
            if(!actor||actor.elapsed<=last)return;
            if(!mesh){
                actor.balanceTrial=balance;
                if(duel)actor.LoadDuelRoute(mirror);
                actor.settleTrial=settle;
                actor.arcTrial=arc;
                actor.edgeTrial=edgeTest;
                actor.laneTrial=lane;
                actor.pivotTrial=pivot;
                actor.guideTrial=guide;
                actor.sweepTrial=sweep;
                actor.curveTrial=curve;
                actor.marginTrial=margin;
                actor.blendTrial=blend&&!toe;
                actor.windowTrial=window;
                actor.plantTrial=plant;
                actor.rampTrial=ramp;
                actor.coastTrial=coast;
                actor.projectTrial=project;
                actor.reserveTrial=reserve;
                actor.targetTrial=targetTrial;
                actor.softTrial=soft;
                actor.quietTrial=quiet;
                actor.fixedTrial=fixedAim;
                actor.featherTrial=feather;
                actor.landingTrial=landing;
                actor.alternateRoute=alternate;
                actor.unseenRoute=FieldSeries.Validation;
                actor.switchback=FieldSeries.Switchback;
                actor.zigzag=FieldSeries.Zigzag;
                actor.corridorStudy=FieldSeries.BootMode;
                actor.turnStudy=FieldSeries.Has("-cinzaInertia")?1:FieldSeries.Has("-cinzaLimit")?2:0;
                actor.reverseInput=reverseInput;
                if(edgeTest)actor.descentLimit=7.5f;
                if(arc)actor.descentLimit=7.5f;
                if(descent&&free)actor.descentLimit=7.5f;
                if(free)actor.BeginFreeReview(true);else if(SessionState.GetBool(Key+".online",false))actor.PrepareOnline();else if(SessionState.GetBool(Key+".plan",false))actor.PreparePlan();
                mesh=new Mesh();
                shoes=actor.GetComponentsInChildren<SkinnedMeshRenderer>().Where(s=>s.name.StartsWith("Sole")).OrderBy(s=>s.name).ToArray();
                if(balance){
                    boots=actor.GetComponentsInChildren<SkinnedMeshRenderer>().Where(s=>s.name=="BootLeft"||s.name=="BootRight").OrderBy(s=>s.name).ToArray();
                    if(boots.Length!=2)throw new System.Exception("boot count "+boots.Length);
                }
                if(shoes.Length!=2)throw new System.Exception("sole count "+shoes.Length);
                previous=new Vector3[2][];
                output.Add("time,dt,phase,shoe,low,near,count,dx,dz,travel,peak,rootX,rootZ,swayX,swayZ,chestX,chestZ,ankleX,ankleY,ankleZ,knee,handX,handY,handZ,heading");
            }
            for(int j=0;j<2;j++){
                var shoe=shoes[j];shoe.BakeMesh(mesh);
                var vertices=mesh.vertices;
                var touches=new bool[vertices.Length];
                float low=99,travel=0,peak=0;
                Vector3 sum=Vector3.zero;
                int near=0;
                for(int i=0;i<vertices.Length;i++){
                    var p=vertices[i]=shoe.transform.position+shoe.transform.rotation*vertices[i];
                    if(!Physics.Raycast(p+Vector3.up*.45f,Vector3.down,out var floor,1.5f,1))continue;
                    float gap=p.y-floor.point.y;low=Mathf.Min(low,gap);
                    touches[i]=gap<=.012f;
                    if(!touches[i]||previous[j]==null||!contact[j][i])continue;
                    Vector3 delta=p-previous[j][i];delta.y=0;
                    near++;sum+=delta;travel+=delta.magnitude;peak=Mathf.Max(peak,delta.magnitude);
                }
                if(low>10)throw new System.Exception("no floor");
                if(near>0){sum/=near;travel/=near;}
                var root=actor.transform.position;
                var chest=actor.a.GetBoneTransform(HumanBodyBones.Chest).position-actor.a.GetBoneTransform(HumanBodyBones.Hips).position;
                Vector3 Bone(HumanBodyBones id)=>actor.a.GetBoneTransform(id).position;
                bool left=shoe.name=="SoleLeft";
                var ankle=Bone(left?HumanBodyBones.LeftFoot:HumanBodyBones.RightFoot);
                var knee=Bone(left?HumanBodyBones.LeftLowerLeg:HumanBodyBones.RightLowerLeg);
                var hip=Bone(left?HumanBodyBones.LeftUpperLeg:HumanBodyBones.RightUpperLeg);
                var hand=Bone(left?HumanBodyBones.LeftHand:HumanBodyBones.RightHand);
                float angle=Vector3.Angle(knee-hip,ankle-knee);
                if(FieldSeries.KneePhase){
                    var across=(Bone(HumanBodyBones.RightUpperLeg)-Bone(HumanBodyBones.LeftUpperLeg)).normalized;
                    var toeDir=(Bone(left?HumanBodyBones.LeftToes:HumanBodyBones.RightToes)-ankle).normalized;
                    var state=actor.a.GetCurrentAnimatorStateInfo(0);
                    legs.Add(System.FormattableString.Invariant($"{actor.elapsed:F6},{j},{low:R},{angle:R},{hip.x:R},{hip.y:R},{hip.z:R},{knee.x:R},{knee.y:R},{knee.z:R},{ankle.x:R},{ankle.y:R},{ankle.z:R},{across.x:R},{across.y:R},{across.z:R},{toeDir.x:R},{toeDir.y:R},{toeDir.z:R},{state.shortNameHash},{state.normalizedTime:R}"));
                }
                if(balance){
                    var target=actor.Aim(j);
                    float length=(hip-knee).magnitude+(ankle-knee).magnitude;
                    aims.Add(System.FormattableString.Invariant($"{actor.elapsed:F6},{actor.phase},{shoe.name},{target.x:F6},{target.y:F6},{target.z:F6},{hip.x:F6},{hip.y:F6},{hip.z:F6},{length:F6},{(hip-target).magnitude:F6},{(ankle-target).magnitude:F6},{actor.PelvisAdjustment:F6},{actor.HipInput.x:F6},{actor.HipInput.y:F6},{actor.BaseOffset.x:F6},{actor.BaseOffset.y:F6},{actor.LateralOffset.x:F6},{actor.ReachOffset.x:F6},{actor.ReachOffset.y:F6}"));
                }
                output.Add(System.FormattableString.Invariant($"{actor.elapsed:F6},{actor.elapsed-last:F6},{actor.phase},{shoe.name},{low:F6},{near},{vertices.Length},{sum.x:F6},{sum.z:F6},{travel:F6},{peak:F6},{root.x:F6},{root.z:F6},{actor.sway.x:F6},{actor.sway.y:F6},{chest.x:F6},{chest.z:F6},{ankle.x:F6},{ankle.y:F6},{ankle.z:F6},{angle:F3},{hand.x:F6},{hand.y:F6},{hand.z:F6},{actor.transform.eulerAngles.y:F4}"));
                previous[j]=vertices;contact[j]=touches;
            }
            if(balance){
                Vector3 Joint(HumanBodyBones id)=>actor.a.GetBoneTransform(id).position;
                var gap=Separation(previous[0],previous[1]);
                var pair=new Vector3[2][];
                for(int j=0;j<2;j++){
                    var boot=boots[j];
                    boot.BakeMesh(mesh);
                    var tr=boot.transform;
                    pair[j]=mesh.vertices.Select(v=>tr.position+tr.rotation*v).Concat(previous[j]).ToArray();
                }
                float full=Separation(pair[0],pair[1]);
                float swept=lastPair==null?full:Swept(lastPair,pair,3);
                if((FieldSeries.MeshCheck||FieldSeries.BootAxis)&&lastPair!=null&&swept<=.001f){
                    string dest="Docs/TechnicalResearch/ComparativeResults/"+FieldSeries.Subfolder+(reverseInput?"ReverseInput/":"Alternate/")+"Reserve/";
                    Directory.CreateDirectory(dest);
                    using var writer=new BinaryWriter(File.Create(dest+$"Boot-{hz}-{clearance.Count}.bin"));
                    writer.Write(last);writer.Write(actor.elapsed);
                    for(int leg=0;leg<2;leg++){
                        var upper=boots[leg].sharedMesh;
                        var sole=shoes[leg].sharedMesh;
                        if(upper.vertexCount+sole.vertexCount!=pair[leg].Length)throw new System.Exception("vertex count");
                        int[] indices=upper.triangles.Concat(sole.triangles.Select(i=>i+upper.vertexCount)).ToArray();
                        writer.Write(pair[leg].Length);writer.Write(indices.Length);
                        foreach(int index in indices)writer.Write(index);
                        foreach(var frame in new[]{lastPair[leg],pair[leg]})
                            foreach(var v in frame){writer.Write(v.x);writer.Write(v.y);writer.Write(v.z);}
                    }
                }
                lastPair=pair;
                var knees=Joint(HumanBodyBones.RightLowerLeg)-Joint(HumanBodyBones.LeftLowerLeg);
                clearance.Add(System.FormattableString.Invariant($"{actor.elapsed:F6},{actor.phase},{gap*1000:F3},{knees.magnitude*1000:F3},{Vector3.Dot(knees,actor.transform.right)*1000:F3},{full*1000:F3},{swept*1000:F3}"));
            }
            if(balance && duel && !mirror && hz==60){
                foreach(int ms in new[]{1250,1570,2770,2920,3170,3280,4320,8530,8590,10100})
                    if(last*1000<ms && actor.elapsed*1000>=ms)Capture(actor.cam,ms);
            }
            if(!balance && !duel && hz==60 && SessionState.GetBool(Key+".online",false)){
                foreach(int ms in new[]{3900,6900,7250,8640,9350,13100,15700,21900})
                    if(last*1000<ms && actor.elapsed*1000>=ms)Capture(actor.cam,ms);
            }
            if(free && !alternate && !edgeTest && !arc && !descent && !settle && hz==60){
                foreach(int ms in new[]{2800,3750,4180,5670,7000,7900,9200})
                    if(last*1000<ms && actor.elapsed*1000>=ms)Capture(actor.cam,ms);
            }
            last=actor.elapsed;
            if(last<(duel||free?12:25))return;
            string resultDir="Docs/TechnicalResearch/ComparativeResults/"+FieldSeries.Subfolder+(reverseInput?"ReverseInput/":alternate?"Alternate/":"")+(project?"Project/":reserve?"Reserve/":quiet?"Quiet/":soft?"Soft/":targetTrial?"Target/":feather?"Feather/":fixedAim?"Fixed/":coast?"Coast/":ramp?"Ramp/":plant?"Plant/":window?"Window/":toe?"Toe/":landing?"Landing/":blend?"Blend/":margin?"Margin/":curve?"Curve/":sweep?"Sweep/":guide?"Guide/":pivot?"Pivot/":lane?"Lane/":edgeTest?"Edge/":arc?"Arc/":settle?"Settle/":descent&&free?"Descent/":"");
            Directory.CreateDirectory(resultDir);
            if(FieldSeries.KneePhase)File.WriteAllLines(resultDir+$"Leg{hz}.csv",new[]{"time,side,low,bend,hx,hy,hz,kx,ky,kz,ax,ay,az,rx,ry,rz,tx,ty,tz,state,clock"}.Concat(legs));
            File.WriteAllLines(resultDir+"FieldSlip"+(free?"Free":balance && !duel?"Terrain":mirror?"Mirror":balance?"Balance":duel?"Duel":"")+(SessionState.GetBool(Key+".online",false)?"Online"+(hz==60?"":hz.ToString()):SessionState.GetBool(Key+".plan",false)?"Plan":"")+".csv",output);
            if(balance)File.WriteAllLines(resultDir+(free?"Free":!duel?"Terrain":mirror?"Mirror":"")+$"Aim{hz}.csv",aims);
            if(balance)File.WriteAllLines(resultDir+(free?"Free":!duel?"Terrain":mirror?"Mirror":"")+$"Clearance{hz}.csv",new[]{"time,phase,gapMm,kneeMm,kneeWidthMm,fullMm,sweptMm"}.Concat(clearance));
            if(actor.switchback)File.WriteAllLines(resultDir+$"IK{hz}.csv",new[]{"ticks,frequency"}.Concat(actor.ikSamples.Select(v=>$"{v},{System.Diagnostics.Stopwatch.Frequency}")));
            if(alternate)File.WriteAllLines(resultDir+$"Cost{hz}.csv",new[]{"attempts,changes,rays",$"{actor.edgeAttempts},{actor.edgeChanges},{actor.edgeRays}"});
            Debug.Log($"SLIP PASS {output.Count-1} {actor.checks}");
            SessionState.SetInt(Key,0);
            if(!FieldSeries.Finish())EditorApplication.Exit(0);
        }catch(System.Exception e){SessionState.SetInt(Key,0);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
