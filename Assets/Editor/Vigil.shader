Shader "Cinza/Lab/Vigil" {
 Properties { _Base("Stone",Color)=(.39,.36,.32,1) _UseTint("Tint",Float)=1 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _Base;
   float _UseTint;
   CBUFFER_END
   struct V {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;float3 base:COLOR;};
   V vert(float3 p:POSITION,float3 n:NORMAL,float4 color:COLOR){
    V o;o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);
    o.n=TransformObjectToWorldNormal(n);o.base=lerp(_Base.rgb,color.rgb,_UseTint);return o;
   }
   float grain(float3 p){
    float3 f=frac(p*.1031);f+=dot(f,f.yzx+31.32);return frac((f.x+f.y)*f.z);
   }
   float strata(float3 p){
    float3 i=floor(p),f=smoothstep(0.,1.,frac(p));
    float4 a=float4(grain(i),grain(i+float3(0,1,0)),grain(i+float3(0,0,1)),grain(i+float3(0,1,1)));
    float4 b=float4(grain(i+float3(1,0,0)),grain(i+float3(1,1,0)),grain(i+float3(1,0,1)),grain(i+1));
    float4 s=lerp(a,b,f.x);
    float2 t=lerp(s.xz,s.yw,f.y);return lerp(t.x,t.y,f.z);
   }
   float pointLight(float3 p,float3 n,float3 source,float power){
    float3 d=source-p;return power*(.15+.85*saturate(dot(n,normalize(d))))/(.13+dot(d,d));
   }
   half4 frag(V i):SV_Target{
    float3 p=i.w,n=normalize(i.n);
    float rough=strata(p*4)*.44+strata(p*float3(15,25,15))*.30+strata(p*51)*.18+grain(floor(p*140))*.08;
    float stain=strata(p*float3(2.7,1,2.7))*.7+rough*.3;
    float moss=smoothstep(.57,.73,stain+.06*n.y-.08*smoothstep(0,2,p.y));
    float3 stone=lerp(i.base*float3(.88,.94,1.03),float3(.047,.084,.039),moss);
    float seam=abs(rough-.41);
    stone*=.34+rough*1.23+.11*smoothstep(0,.023,seam);
    float3 sky=float3(.22,.31,.46)*(.6+.4*n.y);
    float sun=saturate(dot(n,normalize(float3(-.5,.85,-.35))));
    float dapple=smoothstep(.24,.79,strata(float3(p.xz*.86+p.y*.31,0)));
    float shade=1-.78*smoothstep(-.5,2.6,p.z);
    float3 light=sky+float3(.66,.62,.49)*sun*dapple;
    light*=shade;
    float3 a=float3(abs(p.x),p.yz);float3 nn=float3(n.x*sign(p.x),n.yz);
    float warmth=pointLight(a,nn,float3(.72,1.34,4.69),2.2)+pointLight(a,nn,float3(1.38,1.8,-.79),1.7);
    warmth+=pointLight(p,n,float3(0,2.21,4.95),.85);
    light+=float3(1,.39,.105)*warmth;
    float ao=.68+.32*smoothstep(.05,.4,p.y);
    if(n.y>.85)ao=1-.64*smoothstep(1.65,2.52,abs(p.x));
    float3 rgb=stone*light*ao;
    float rim=pow(1-saturate(dot(normalize(_WorldSpaceCameraPos-p),n)),4);
    rgb+=rim*.035*float3(.5,.65,.87);
    return half4(rgb,1);
   }
   ENDHLSL
  }
 }
}
