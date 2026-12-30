using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
[InitializeOnLoad]
public static class LabCheck {
    const string key="Cinza.TestRunning";
    static LabCheck(){ EditorApplication.update+=Tick; }
    public static void Run(){
        EditorSceneManager.OpenScene("Assets/CharacterLab/Lab.unity");
        mask=0; SessionState.SetBool(key,true);
        EditorApplication.EnterPlaymode();
    }
    static int mask {get=>SessionState.GetInt("LabMask",0);set=>SessionState.SetInt("LabMask",value);}
    static void Tick(){
        if(!SessionState.GetBool(key,false)||!EditorApplication.isPlaying||!Application.isPlaying)return;
        var lab=Object.FindAnyObjectByType<LabMotion>();
        if(!lab)return;
        Time.captureFramerate=30;
        if(Time.time<.6f)return;
        var a=lab.GetComponent<Animator>();
        var state=a.GetCurrentAnimatorStateInfo(0);
        for(int i=0;i<4;i++){
            if(!state.IsName(LabMotion.States[i])||(mask&(1<<i))!=0||Time.time<3*i+1.55f)continue;
            var hand=a.GetBoneTransform(HumanBodyBones.RightHand);
            var foot=a.GetBoneTransform(HumanBodyBones.LeftFoot);
            var skin=lab.GetComponentInChildren<SkinnedMeshRenderer>();
            var m=new Mesh();skin.BakeMesh(m);
            Debug.Log($"LAB CHECK {i} hand={hand.position} gripError={Vector3.Distance(hand.position,lab.grip.position)} foot={foot.position} size={m.bounds.size} mats={skin.sharedMesh.subMeshCount}");
            Object.Destroy(m);
            var rt=RenderTexture.GetTemporary(480,540,24);
            var old=RenderTexture.active;
            lab.viewer.targetTexture=rt;lab.viewer.Render();RenderTexture.active=rt;
            var image=new Texture2D(480,540,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,480,540),0,0);image.Apply();
            File.WriteAllBytes("Logs/Lab"+i+".png",image.EncodeToPNG());
            Object.Destroy(image);lab.viewer.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
            if(i!=3 || Vector3.Distance(hand.position,lab.grip.position)<.02f)mask|=1<<i;
        }
        if(Time.time<11.8f)return;
        SessionState.SetBool(key,false);
        bool ok=mask==15&&lab.feet>0&&lab.hands>0&&!GameObject.Find("Cinza");
        Debug.Log($"LAB RESULT {ok} mask={mask} feet={lab.feet} hands={lab.hands}");
        EditorApplication.Exit(ok?0:1);
    }
}


