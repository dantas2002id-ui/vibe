using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public partial class Sanctuary : MonoBehaviour
{
    Dictionary<string, Material> palette = new();
    Transform terrain;
    static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
    static Color ColorOf(string hex) { ColorUtility.TryParseHtmlString("#"+hex.TrimStart('+'),out var c); return c; }
    Material Paint(string key)
    {
        if(!palette.TryGetValue(key,out var m)){
            m=new Material(Resources.Load<Shader>("Stone"));
            m.SetColor("_Tint",ColorOf(key));
            m.SetFloat("_Glow",key.StartsWith("+")?1:0);
            m.SetFloat("_Finish",key==Steel||key==Iron||key==Gold||key==BlackSteel||key==Edge?1:key==Azure||key==Wine?2:key==Mail?3:0);
            palette.Add(key,m);
        }
        return m;
    }
    Transform Node(Transform parent,string label,Vector3 at){
        var t=new GameObject(label).transform;
        t.SetParent(parent,false); t.localPosition=at; return t;
    }
    Transform Box(Transform parent,Vector3 at,Vector3 scale,string color,float yaw=0, bool round=false){
        var t=GameObject.CreatePrimitive(round?PrimitiveType.Cylinder:PrimitiveType.Cube).transform;
        Destroy(t.GetComponent<Collider>());
        t.SetParent(parent,false); t.localPosition=at; t.localScale=scale;
        t.localRotation=Quaternion.Euler(0,yaw,0);
        t.GetComponent<Renderer>().sharedMaterial=Paint(color);
        return t;
    }
    static Vector3 Dir(float a)=>Quaternion.Euler(0,a,0)*Vector3.forward;
    readonly Transform[] horns=new Transform[2];
}
