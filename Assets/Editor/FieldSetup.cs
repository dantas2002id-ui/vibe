using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using System.Linq;
using System;
public static class FieldSetup {
    const string dir="Assets/FieldLab/", fbx=dir+"Field.fbx";
    public static void Verify(){Build();FieldCheck.Run();}
    public static void Build(){
        var importer=(ModelImporter)AssetImporter.GetAtPath(fbx);
        importer.animationType=ModelImporterAnimationType.Human;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation=true;
        importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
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
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(dir+"Field.controller")??AnimatorController.CreateAnimatorControllerAtPath(dir+"Field.controller");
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

        var lab=model.AddComponent<FieldMotion>();
        var skins=model.GetComponentsInChildren<SkinnedMeshRenderer>();
        Texture2D Detail(bool normal){
            string file=dir+(normal?"WeaveNormal":"Pigment")+".asset";
            var prev=AssetDatabase.LoadAssetAtPath<Texture2D>(file);
            if(prev)return prev;
            var tex=new Texture2D(256,256,TextureFormat.RGBA32,true,true);
            for(int y=0;y<256;y++)for(int x=0;x<256;x++){
                float u=x*Mathf.PI/128,v=y*Mathf.PI/128;
                float h=.855f+.058f*Mathf.Sin(7*u+Mathf.Sin(9*v))+.044f*Mathf.Sin(23*v+4*Mathf.Sin(13*u))+.027f*Mathf.Cos(31*u+45*v);
                tex.SetPixel(x,y,normal?new Color(.5f+.084f*Mathf.Sin(64*u),.5f+.078f*Mathf.Cos(64*v),1,1):new Color(h,h*.978f,h*.95f));
            }
            tex.Apply();AssetDatabase.CreateAsset(tex,file);return tex;
        }
        var pigment=Detail(false);var bump=Detail(true);
        Material Finish(string name){
            string hex=name switch{
                "Hemp"=>"D9C197","Skin"=>"BC7959","Chestnut"=>"66342B","Hide"=>"373344","Boot"=>"38241E",
                "Moss"=>"73703E","Bronze"=>"C78F52","Ivory"=>"E1C9A4","Iris"=>"263025","Umber"=>"341E1C","Auburn"=>"4B2721","Dark"=>"25191B",
                "Stone"=>"474E50","Steel"=>"BDCBCD","Target"=>"A45333",_=>"38212A"};
            var path=dir+name+".mat";
            var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path);}
            ColorUtility.TryParseHtmlString("#"+hex,out var col);
            mat.color=col;
            bool metal=name=="Steel"||name=="Bronze";
            mat.SetFloat("_Smoothness",metal?.52f:name=="Skin"?.19f:.14f);
            mat.SetFloat("_Metallic",metal?.64f:0);
            mat.SetFloat("_Cull",0);
            if(name is "Skin" or "Chestnut" or "Hemp" or "Hide" or "Moss"){
                mat.SetTexture("_BaseMap",pigment);
                mat.SetTexture("_BumpMap",bump);mat.EnableKeyword("_NORMALMAP");
                mat.SetFloat("_BumpScale",name=="Skin"?.15f:.63f);
                mat.mainTextureScale=Vector2.one*(name=="Skin"?2:7);
            }
            EditorUtility.SetDirty(mat);return mat;
        }
        foreach(var sk in skins){
            Debug.Log("FIELD SKIN "+sk.name+" "+string.Join(",",sk.sharedMaterials.Select(m=>m.name)));
            sk.sharedMaterials=sk.sharedMaterials.Select(m=>Finish(m.name.Split('.')[0])).ToArray();
            if(sk.name.StartsWith("Temple")||sk.name=="Crown")sk.sharedMaterial=Finish("Dark");
            if(sk.name=="Hair")sk.sharedMaterial=Finish("Auburn");
            sk.updateWhenOffscreen=true;
        }
        lab.armour=skins.Where(s=>s.name.StartsWith("Pauldron")||s.name.StartsWith("Jerkin")).Select(s=>s.gameObject).ToArray();
        Transform Piece(string name,Vector3 pos,Vector3 size,string material="Stone",Transform parent=null){
            var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;
            o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=size;
            o.GetComponent<Renderer>().sharedMaterial=Finish(material);
            if(parent)UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());
            return o.transform;
        }
        Piece("Slate",new Vector3(0,-.10f,-1),new Vector3(10,.2f,8));
        Piece("Ramp",new Vector3(0,.20f,4.52f),new Vector3(5,.2f,3.06f),"Hide").rotation=Quaternion.Euler(-11.31f,0,0);
        for(int i=0;i<5;i++)Piece("Step",new Vector3(0,.62f+i*.12f,6.2f+i*.4f),new Vector3(5,.2f,.4f));
        for(int i=0;i<10;i++)Piece("Rock",new Vector3(0,1.09f+.038f*Mathf.Sin(i*2),8.2f+i*.4f),new Vector3(5,.2f,.4f),"Hide").rotation=Quaternion.Euler(0,0,3*Mathf.Sin(i));
        for(int i=0;i<5;i++)Piece("Obstacle",new Vector3(-1.92f,.25f+i*.26f,2+i*2),new Vector3(.4f,.8f,.45f),"Chestnut");
        lab.enemy=Piece("Target",new Vector3(-.35f,.8f,1.08f),new Vector3(.16f,1.6f,.16f),"Target");
        Piece("Guard",new Vector3(0,.21f,0),new Vector3(4,.06f,1.2f),"Bronze",lab.enemy);
        lab.blade=new GameObject("Longsword").transform;
        Piece("Grip",new Vector3(0,-.05f,0),new Vector3(.034f,.34f,.034f),"Boot",lab.blade);
        Piece("Guard",new Vector3(0,.115f,0),new Vector3(.24f,.032f,.04f),"Bronze",lab.blade);
        var steel=Piece("Blade",new Vector3(0,.12f,0),Vector3.one,"Steel",lab.blade);
        var bladeMesh=AssetDatabase.LoadAssetAtPath<Mesh>(dir+"Edge.asset");
        if(!bladeMesh){
            bladeMesh=new Mesh{name="Ridge"};
            var v=new System.Collections.Generic.List<Vector3>();
            var tri=new System.Collections.Generic.List<int>();
            for(int j=0;j<4;j++){
                float w=new[]{.035f,.027f,.016f,.0003f}[j],y=new[]{0,.16f,.735f,.86f}[j];
                v.Add(new Vector3(-w,y,0));v.Add(new Vector3(0,y,w*.31f));
                v.Add(new Vector3(w,y,0));v.Add(new Vector3(0,y,-w*.31f));
                if(j>0)for(int n=0;n<4;n++){
                    int p=j*4+n,q=j*4+(n+1)%4;
                    tri.AddRange(new[]{p-4,q-4,p,p,q-4,q});
                }
            }
            bladeMesh.SetVertices(v);bladeMesh.SetTriangles(tri,0);bladeMesh.RecalculateNormals();
            AssetDatabase.CreateAsset(bladeMesh,dir+"Edge.asset");
        }
        steel.GetComponent<MeshFilter>().sharedMesh=bladeMesh;
        Piece("Pommel",new Vector3(0,-.22f,0),new Vector3(.052f,.072f,.05f),"Bronze",lab.blade);
        lab.sun=new GameObject("Warm light").AddComponent<Light>();lab.sun.type=LightType.Directional;
        lab.sun.shadows=LightShadows.Soft;
        lab.cam=new GameObject("Shoulder").AddComponent<Camera>();
        lab.cam.clearFlags=CameraClearFlags.SolidColor;lab.cam.backgroundColor=new Color(.16f,.19f,.22f);
        lab.cam.transform.position=new Vector3(0,1,3);lab.cam.transform.rotation=Quaternion.Euler(0,180,0);
        EditorSceneManager.SaveScene(scene,dir+"Field.unity");AssetDatabase.SaveAssets();
    }
}



