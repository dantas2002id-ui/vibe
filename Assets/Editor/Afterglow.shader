Shader "Cinza/Lab/Afterglow" {
 Properties { _Mist("Mist",Float)=0 _Focus("Focus",Vector)=(0,0,0,0) _Hands("Hands",Vector)=(0,0,0,0) _Edge("Blade",Vector)=(0,0,0,0) }
 SubShader {
  Tags {"Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
   CBUFFER_START(UnityPerMaterial)
   float _Mist;
   float4 _Focus,_Hands,_Edge;
   CBUFFER_END
   V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
    V o;o.pos=TransformObjectToHClip(p);o.uv=uv;return o;
   }
   half4 frag(V i):SV_Target{
    float2 xy=i.uv*2-1;
    if(_Mist>.5){
     float2 pixel=i.pos.xy;
     float gap=min(length(pixel-_Focus.xy),length(pixel-_Focus.zw));
     float visibility=smoothstep(.21,.36,gap/_ScreenParams.y);
     float2 axis=_Edge.zw-_Edge.xy;
     float2 closest=_Edge.xy+axis*saturate(dot(pixel-_Edge.xy,axis)/max(1,dot(axis,axis)));
     float clearance=min(length(pixel-closest),min(length(pixel-_Hands.xy),length(pixel-_Hands.zw)));
     visibility*=smoothstep(.092,.25,clearance/_ScreenParams.y);
     return half4(.32,.42,.49,.26*visibility*pow(saturate(1-dot(xy,xy)),2));
    }
    return half4(1,.43,.13,.55*i.uv.x*saturate(1-abs(xy.y)));
   }
   ENDHLSL
  }
 }
}



