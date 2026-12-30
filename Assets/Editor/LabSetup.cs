using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using System.Linq;
using System;
public static class LabSetup {
    const string dir="Assets/CharacterLab/", fbx=dir+"Lab.fbx";
    public static void Verify(){Build();LabCheck.Run();}
    public static void Build(){
        var importer=(ModelImporter)AssetImporter.GetAtPath(fbx);
        importer.animationType=ModelImporterAnimationType.Human;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation=true;
        importer.materialImportMode=ModelImporterMaterialImportMode.None;
        importer.SaveAndReimport();
        var clips=Enumerable.Range(0,4).Select(i=>{
            var c=importer.defaultClipAnimations[0];
            c.name=LabMotion.States[i];
            c.firstFrame=new[]{0,61,94,115}[i];
            c.lastFrame=new[]{60,93,114,168}[i];
            c.loopTime=true;c.lockRootRotation=true;c.lockRootHeightY=true;c.lockRootPositionXZ=true;
            return c;
        }).ToArray();
        importer.clipAnimations=clips;
        importer.SaveAndReimport();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(fbx));
        model.name="Cinza Study";
        var a=model.GetComponent<Animator>();
        if(!a || !a.avatar || !a.avatar.isValid || !a.avatar.isHuman)throw new Exception("Invalid avatar");
        var mesh=model.GetComponentInChildren<SkinnedMeshRenderer>();
        Debug.Log($"LAB HUMAN {a.avatar.isHuman} height={mesh.bounds.size.y} bones={mesh.bones.Length} submeshes={mesh.sharedMesh.subMeshCount}");
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(dir+"Lab.controller")??AnimatorController.CreateAnimatorControllerAtPath(dir+"Lab.controller");
        var layers=controller.layers;
        layers[0].iKPass=true;controller.layers=layers;
        var sm=controller.layers[0].stateMachine;
        foreach(var name in LabMotion.States){
            var clip=AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().Single(x=>x.name==name);
            var state=sm.states.Select(x=>x.state).FirstOrDefault(x=>x.name==name)??sm.AddState(name);
            state.motion=clip;
            if(name=="Idle")sm.defaultState=state;
            Debug.Log("LAB CLIP "+name+" "+clip.length+" "+clip.humanMotion);
        }
        a.runtimeAnimatorController=controller;a.applyRootMotion=false;
        var lab=model.AddComponent<LabMotion>();
        Material Mat(string name,Color color){
            var path=dir+name+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.color=color;AssetDatabase.CreateAsset(mat,path);}
            return mat;
        }
        mesh.sharedMaterials=new[]{Mat("Canvas",new Color(.18f,.36f,.42f)),Mat("Leather",new Color(.27f,.16f,.12f)),Mat("Trim",new Color(.82f,.52f,.21f)),Mat("Mask",new Color(.78f,.69f,.57f))};
        var slots=mesh.sharedMaterials;
        mesh.sharedMaterials=new[]{slots[3],slots[0],slots[2],slots[1]};
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.localScale=new Vector3(9,.1f,9);
        floor.transform.position=Vector3.down*.05f;
        floor.GetComponent<Renderer>().sharedMaterial=Mat("Floor",new Color(.21f,.24f,.27f));
        lab.grip=new GameObject("Grip target").transform;
        lab.grip.position=new Vector3(.25f,1.04f,.32f);
        var sun=new GameObject("Key").AddComponent<Light>();sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(45,155,0);sun.intensity=2;
        lab.viewer=new GameObject("Lab camera").AddComponent<Camera>();
        lab.viewer.fieldOfView=38;lab.viewer.clearFlags=CameraClearFlags.SolidColor;
        lab.viewer.backgroundColor=new Color(.12f,.15f,.19f);
        lab.viewer.transform.position=new Vector3(.45f,1.2f,3.05f);
        lab.viewer.transform.LookAt(Vector3.up*.86f);
        EditorSceneManager.SaveScene(scene,dir+"Lab.unity");AssetDatabase.SaveAssets();
        Debug.Log("LAB SAVED");
    }
}

