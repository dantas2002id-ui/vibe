using UnityEngine;
public partial class Sanctuary
{
    GUIStyle label;
    Font serif;
    bool hints;
    Texture2D[] seals;
    readonly System.Collections.Generic.Dictionary<string,Color> inks=new();
    Color Ink(string hex){
        if(!inks.TryGetValue(hex,out var c)) inks[hex]=c=ColorOf(hex);
        return c;
    }
    void RectFill(float x,float y,float w,float h,string hex){
        if(w<=0||h<=0)return;
        GUI.color=Ink(hex); GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture); GUI.color=Color.white;
    }
    Texture2D Seal(int type){
        var t=new Texture2D(33,33,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
        var a=new Color[1089];
        void Dot(int x,int y,string col)=>a[16+x+33*(16-y)]=Ink(col);
        for(int j=-16;j<=16;j++)for(int i=-16;i<=16;i++){
            int x=Mathf.Abs(i),y=Mathf.Abs(j);
            int d=type==0?Mathf.Max(x+3,Mathf.Max(-j+3,j+x*2/3)):x+y;
            if(d>16)continue;
            Dot(i,j,d==16?"100e10":d==15?(i+j<0?"f5d89a":"a5804a"):d==14?"4e3727":d==13?"b49965":type==0?"142935":type==1?"0c2333":"311423");
            if(d>11)continue;
            if(type==0){
                if((x==0&&j>=-8&&j<=10)||(x==1&&y<4)||(x==y-5&&j<0&&y<=7)||
                   (j==3-x&&x<=8)||(x==8&&j>=-9&&j<=-5)||(x==5&&j>=-8&&j<=-2)||
                   (x==9-y&&j<0&&x>=5)||(y==7-x&&j>=0&&x<4)) Dot(i,j,i<=0?"ffe3a0":"c39754");
            }else if(type==1){
                if(x+y<9) Dot(i,j,"144663");
                if(x==0||y==0||(x==y&&x<=4)||(x+y==6&&Mathf.Min(x,y)<=2))
                    Dot(i,j,x+y<4?"f1ffff":"73d9ff");
            }else{
                if(x+y<9)Dot(i,j,"6e1e31");
                if((j<0&&i>=-4-j/2&&i<=2-j/3)||(j>=0&&i>=-2-j/3&&i<=4-j/2))
                    Dot(i,j,Mathf.Abs(i+j/2)<2?"fff1ac":"ff493e");
                if(x==7&&y==2||x==5&&y==5)Dot(i,j,"ff9270");
            }
        }
        t.SetPixels(a);t.Apply(false,true);return t;
    }
    void Gem(float x,float y,string tint){
        RectFill(x-5,y-2,10,4,"211911");RectFill(x-2,y-5,4,10,"211911");
        RectFill(x-4,y-1,8,2,tint);RectFill(x-1,y-4,2,8,tint);RectFill(x-2,y-2,4,4,tint);
        RectFill(x-1,y-1,2,2,"fff4cc");
    }
    void Bar(float x,float y,float w,float h,float ratio,string color,bool symmetric=false){
        ratio=Mathf.Clamp01(ratio);
        RectFill(x-4,y-3,w+8,h+6,"100f11");
        RectFill(x-2,y-2,w+4,h+4,"9c7643");
        RectFill(x-1,y-1,w+2,h+2,"140f10");
        RectFill(x,y,w,h,"30272a");
        float start=x+(symmetric?w*(1-ratio)/2:0);
        RectFill(start,y,w*ratio,h,color);
        RectFill(start,y,w*ratio,2,"ffefbd65");
        RectFill(start,y+h-2,w*ratio,2,"1d08145c");
        Gem(x+w+3,y+h/2,"d3ad67");
        if(symmetric){
            Gem(x-3,y+h/2,"d3ad67");
            Gem(x+w/2,y+h/2,ratio>.82f?"ff6034":"eec879");
        }
    }
    void TextAt(float x,float y,string text,int size=16,bool center=false,bool title=false){
        label.font=title?serif:null; label.fontSize=size; label.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        var r=new Rect(x-(center?400:0),y,800,size+8);
        label.normal.textColor=Color.black; GUI.Label(r,text,label);
        r.y-=2; label.normal.textColor=Ink(title?"f6d598":"fff0cd"); GUI.Label(r,text,label);
    }
    void SpellSlot(float x,float y,int id,string key,float timer,float duration){
        GUI.DrawTexture(new Rect(x,y,66,66),seals[id]);
        if(timer>0){
            RectFill(x+13,y+22,40,23,"100e12ee");
            TextAt(x+33,y+22,timer.ToString("0.0"),14,true);
            RectFill(x+15,y+44,36*(1-timer/duration),2,id==1?"84eaff":"ff6947");
        }
        RectFill(x+23,y+55,20,20,"b28e54");RectFill(x+24,y+56,18,18,"16151b");
        TextAt(x+33,y+55,key,13,true);
    }
    void PostureBar(float x,float y,float width,Fighter f){
        float ratio=f.posture/Limit(f);
        Bar(x-width/2,y,width,6,ratio,ratio>.82f?"f05423":ratio>.53f?"e88b28":"e5bb56",true);
    }
    void OnGUI(){
        if(!pixels||Event.current.type!=EventType.Repaint)return;
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),pixels);
        if(PortraitShot)return;
        if(label==null){
            label=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=false,padding=new RectOffset()};
            serif=Font.CreateDynamicFontFromOSFont("Georgia",20);
            seals=new[]{Seal(0),Seal(1),Seal(2)};
        }
        float s=Mathf.Min(Screen.width/1100f,Screen.height/640f),w=Screen.width/s,h=Screen.height/s;
        GUI.matrix=Matrix4x4.Scale(V(s,s,1));
        if(onTrail){
            if(!trailFilm){
                TextAt(30,19,"Trilha do Vale",18,false,true);
                TextAt(w/2,h-44,"WASD  Andar     Shift  Correr     Espaço  Rolar     F  Saltar     R  Reiniciar     F3  Duelo",14,true);
            }
            return;
        }
        float mid=w/2;
        for(int i=0;i<16;i++)RectFill(0,5*i,w,5,fadeInk[i]);
        Bar(68,34,210,11,hero.hp/(float)MaxHeroLife,"bb3433");
        Bar(68,54,171,6,stamina/100,"439c82");
        GUI.DrawTexture(new Rect(17,15,66,66),seals[0]);
        TextAt(85,10,"E R R A N T E",13,false,true);
        TextAt(w-118,17,"Mata das Brumas",17,true,true);
        RectFill(w-193,43,150,1,"a17e51");Gem(w-118,43,"daba77");
        TextAt(w-118,49,(locked?"Mira travada":"Mira livre")+"   ·   F1  Ajuda",12,true);
        if(!common){
            TextAt(mid,7,"T R O L L   D A   M A T A",19,true,true);
            TextAt(mid+180,13,guard.hp+" / "+EnemyLife,12,true);
            Bar(mid-218,38,436,9,EnemyHealthRatio,"a62e32");
            Gem(mid-221,42,"ebc37e");
            PostureBar(mid,57,364,guard);
        }else if(!End){
            var point=cam.WorldToViewportPoint(guard.pos+Vector3.up*2.29f);
            if(point.z>0){
                Bar(w*point.x-67,h*(1-point.y)-13,134,6,EnemyHealthRatio,"c93e38");
                PostureBar(w*point.x,h*(1-point.y),124,guard);
            }
        }
        PostureBar(mid,h-39,316,hero);
        TextAt(mid,h-65,"P O S T U R A",12,true,true);
        SpellSlot(24,h-101,1,"Q",iceCooldown,2.4f);
        SpellSlot(97,h-101,2,"E",rayCooldown,4);
        if(hints&&!End){
            float x=w-295,y=h-260;
            RectFill(x,y,270,236,"110f11ed");
            RectFill(x,y,270,2,"bd955a");RectFill(x,y+234,270,2,"bd955a");
            for(int i=0;i<commands.Length;i++)TextAt(x+14,y+8+i*22,commands[i],13);
        }
        if(!End&&hero.move==Move.Stun&&hero.age>=.4f&&stamina>=25){
            TextAt(w/2,h*.65f,"ESPAÇO   /   RECUPERAR",17,true);
        }else if(!End&&hero.move!=Move.Execute&&guard.move==Move.Stun){
            TextAt(w/2,h*.65f,CanExecute?"CLIQUE ESQUERDO   /   EXECUTAR":"APROXIME-SE",17,true);
        }else if(!End&&feedbackTime>0) TextAt(w/2,h*.68f,feedback,19,true);
        if(!End&&hero.move==Move.Block) TextAt(32,84,"GUARDA",13);
        if((locked||guard.move==Move.Stun)&&!End){
            var p=cam.WorldToViewportPoint(guard.pos+Vector3.up*(common?2.73f:2.94f));
            float x=Mathf.Round(w*p.x),y=Mathf.Round(h*(1-p.y));
            bool broken=guard.move==Move.Stun;
            for(int i=-4;i<=4;i++){
                float half=3*(4-Mathf.Abs(i));
                RectFill(x-half-3,y+3*i-1,2*half+6,4,"171317");
            }
            for(int i=-3;i<=3;i++){
                float half=3*(3-Mathf.Abs(i));
                RectFill(x-half-1,y+3*i,2*half+2,3,broken?"ff3636":"ffda89");
                if(half>2) RectFill(x-half+2,y+3*i,2*half-4,3,"171317");
            }
            RectFill(x-2,y-1,4,5,broken?"ff4738":"ffffff");
        }
        if(End&&!ShowingFinish){
            RectFill(0,h/2-69,w,138,"110e10e5");
            TextAt(w/2,h/2-47,hero.hp==0?"VOCÊ CAIU":common?"GUARDA DERROTADO":"TROLL DERROTADO",32,true,true);
            TextAt(w/2,h/2+13,"R    /    Novo duelo",18,true);
        }
    }

    readonly string[] fadeInk={"09090ea0","09090e96","09090e8c","09090e82","09090e78","09090e6e","09090e64","09090e5a","09090e50","09090e46","09090e3c","09090e32","09090e28","09090e1e","09090e14","09090e0a"};
    readonly string[] commands={"WASD    Mover     Espaço    Rolar","Esquerdo    Combo ou segure p/ forte","Direito    Defesa e parry","Q    Dardo de gelo","E    Raio místico","Tab    Alternar mira","F2    Trocar adversário","R    Reiniciar duelo","Esc    Sair","F3    Trilha de movimento"};
}
