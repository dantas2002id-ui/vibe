using UnityEngine;

public partial class Sanctuary
{
    // Only completed releases count. The current casting animation can't train its own response.
    readonly float[] memory=new float[3];
    float MagePressure {
        get {
#if UNITY_EDITOR
            if(encounter!=null&&encounter.rule==10)return 0;
#endif
            if(common) return 0;
            int count=0;
            foreach(float left in memory) if(left>0) count++;
            return Mathf.Max(0,count-1)*.5f;
        }
    }
    void RememberSpell(){
        if(common) return;
        memory[2]=memory[1];memory[1]=memory[0];memory[0]=9;
#if UNITY_EDITOR
        if(encounter!=null){
            encounter.casts++;
            if(memory[2]>0&&encounter.third<0)encounter.third=encounter.frame;
        }
#endif
        if(MagePressure>0){
            plannedStrike=Move.Idle;
            if(guard.move==Move.Idle) delay=Mathf.Min(delay,.35f);
        }
    }
    void ForgetSpells(float dt){
        for(int i=0;i<memory.Length;i++) memory[i]=Mathf.Max(0,memory[i]-dt);
    }
    float PursuitSpeed=>Mathf.Lerp(Pressing?2.95f:2.12f,3.74f,MagePressure)*(chill>0?.5f:1);
    float DodgeChance=>common?.22f:Mathf.Lerp(.43f,.82f,MagePressure);
}
