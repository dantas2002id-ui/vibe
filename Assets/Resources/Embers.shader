Shader "Cinza/Embers" {
 Properties { _Mode("Mode",Float)=0 }
 SubShader {
 Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 Blend One One
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "LightingStudy.hlsl"
 float _Mode;
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float seed:TEXCOORD1;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
    V o;
    float3 center=TransformObjectToWorld(float3(0,0,0));
    float3 right=UNITY_MATRIX_V[0].xyz;
    float3 up=UNITY_MATRIX_V[1].xyz;
    float3 world=center+(right*p.x+up*p.y)*length(TransformObjectToWorldDir(float3(1,0,0),false));
    if(_Mode==2||_Mode==3){
       float3 end=TransformObjectToWorld(float3(0,0,1));
       float3 axis=normalize(cross(end-center,_WorldSpaceCameraPos-center));
       world=lerp(center,end,uv.y)+axis*p.x*(_Mode==2?.98:.58);
    }
    o.pos=TransformWorldToHClip(world);o.uv=uv;o.seed=dot(center,float3(16,2,3));return o;
 }
 float h(float2 x){float3 p=frac(x.xyx*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
 float n(float2 x){
   float2 i=floor(x),u=frac(x);u=u*u*(3-2*u);
   return lerp(lerp(h(i),h(i+float2(1,0)),u.x),lerp(h(i+float2(0,1)),h(i+1),u.x),u.y);
 }
 half4 frag(V i):SV_Target{
    float2 uv=i.uv;
    float x=2*uv.x-1,y=uv.y,t=_Time.y;
    float3 col=0;
    if(_Mode==0){
       float2 q=float2(x*3.9+i.seed,y*4-t*2.8);
       float gas=.55*n(q)+.29*n(q*2.23)+.16*n(q*5.17-t);
       float width=abs(x+.26*(n(q*.56)-.5)*y);
       float core=1.23-width*3.6-1.94*y+gas*1.24;
       float flame=smoothstep(.29,.46,core)*smoothstep(.209,.285,y);
       col=flame*lerp(float3(.97,.086,.004),float3(2.9,1.46,.352),smoothstep(.4,1.32,core));
       col+=float3(.42,.106,.011)*exp(-6*length(float2(x,y*2-.76)));
       float2 dust=float2(x*21+sin(8*y+t+i.seed),y*14-t*4);
       col+=float3(1,.36,.018)*step(.925,h(floor(dust)))*(1-smoothstep(.025,.131,length(frac(dust)-.5)))*smoothstep(.35,.65,y);
       col*=1-smoothstep(.68,1,length(uv*2-1));
    }else if(_Mode==1){
       float r=length(uv*2-1);
       float wave=n(uv*11-t*2);
       col=_ArcColor.rgb*(exp(-4*r)+2.6*exp(-13*abs(r-.265-.19*wave)))+exp(-24*r)*4;
    }else{
       float a=abs(x+.21*(n(float2(y*11,t*23))-.5)+.08*(n(float2(y*46,t*31))-.5));
       if(_Mode==2){
          float edge=abs(x+.28*sin(y*32-t*25)*sin(y*3.14));
          col=float3(2.5,.029,.042)*(exp(-6*a)+1.9*exp(-62*edge))+float3(3,1.2,1)*exp(-53*a);
       }else{
          col=float3(.29,.82,1.72)*exp(-5*a)*(1-y)*(.42+.75*n(float2(y*19,x*11-t*4)));
       }
    }
    return half4(col,1);
 }
 ENDHLSL
 }
 }
}
