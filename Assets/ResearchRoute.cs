#if UNITY_EDITOR
using UnityEngine;
using System.Collections.Generic;
public partial class Sanctuary {
    void ExportControllerRoute(){
        var rows=new List<string>{"tick,phase,x,z,yaw,knock"};
        ResetFight();
        hero.pos=new Vector3(0,0,-1);
        hero.Face(Vector3.forward);
        const float dt=1f/120;
        for(int tick=0;tick<=1440;tick++){
            Vector3 v=Vector3.zero,aim=Vector3.forward;
            string phase="stance";
            if(tick>=120&&tick<192){phase="forward";v=Vector3.forward*4.6f;}
            if(tick>=192&&tick<264){phase="brake";}
            if(tick>=264&&tick<324){phase="back";v=Vector3.back*4.6f;}
            if(tick>=324&&tick<384){phase="reverse";v=Vector3.forward*4.6f;}
            if(tick>=384&&tick<480){phase="pivot";aim=Vector3.back;}
            if(tick>=480&&tick<540){phase="return";v=Vector3.back*4.6f;aim=Vector3.back;}
            if(tick>=540&&tick<600){phase="face";}
            if(tick>=600&&tick<684){phase="side";v=Vector3.right*2.1f;}
            if(tick>=684&&tick<768){phase="cross";v=Vector3.left*2.1f;}
            if(tick>=840&&tick<1020)phase="block";
            if(tick>=1020&&tick<1200)phase="break";
            if(tick>=1200)phase="lateralHit";
            if(tick==840)hero.knock=Vector3.back*2.2f;
            if(tick==1020)hero.knock=Vector3.back*7;
            if(tick==1200)hero.knock=Vector3.right*7;
            Turn(hero,aim,dt);Walk(hero,v,dt);React(hero,dt);
            rows.Add(System.FormattableString.Invariant($"{tick},{phase},{hero.pos.x:F6},{hero.pos.z:F6},{hero.root.eulerAngles.y:F4},{hero.knock.magnitude:F6}"));
        }
        System.IO.File.WriteAllLines("Docs/TechnicalResearch/ComparativeResults/ControllerRoute.csv",rows);
    }
}
#endif
