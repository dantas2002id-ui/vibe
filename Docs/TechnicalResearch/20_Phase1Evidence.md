# Fase 1 | comparação de marcadores
D = presença literal no PE. E = esquemas comunitários do Smithbox 3.0.0. Omitidos termos sem correspondência. Substrings não provam execução, parâmetros ativos ou tempos. Nenhum conteúdo de pacote lido.

## DS3 · DARK SOULS III\Game\DarkSoulsIII.exe · 10167187 · 1.15.2.0
- D · Movimento → MoveSpeedLevel, MoveDirection, MoveParam, RollingAngle, hknpCharacterProxy, CsHkCharacterProxy, hkbFootIkDriver, hkbFootIkModifier, hkaDefaultAnimatedReferenceFrame, hkbBlenderGenerator, hkbStateMachine, hkbClipGenerator, hkbTransitionEffect, hkbGetUpModifier, hkbHandIkModifier
- D · Combate → BehaviorParam, AtkParam_Pc, AtkParam_Npc, ToughnessParam, EquipParamWeapon, SuperArmor, SprjChrSuperArmorModule, GuardBreak, HitEffectSfxParam, SpEffectParam
- D · IA → NpcThinkParam, NpcAiActionParam, GoalCommon, ComboAttack, ApproachTarget, SidewayMove, GetDist, IsInsideTarget, IsTargetGuard, GetHpRate, GetRandam_Int, GetAttackPassedTime, GetEventRequest, IsInterupt, SetTimer, IsFinishTimer, AddSubGoal
- E · TAE/Defs/Character.xml · 136 entradas. Seleção → 1 AttackBehavior, 224 SetTurnSpeed, 236 RootMotionReduction, 300 ActivateJumpTableEarly, 305 ExtraSuperArmorDurabilityMult, 706 ChrTurnSpeed_ForLock, 760 BoostRootMotionToReachTarget, 781 TurnLowerBody
- E · MoveParam.xml · 39 campos incluindo reservas. Seleção → analogMoveParamId, turn45Angle, turn90Angle
- E · BehaviorParam.xml · 12 campos incluindo reservas. Seleção → behaviorJudgeId, refId, stamina
- E · AtkParam.xml · 184 campos incluindo reservas. Seleção → Hit0_Radius, Hit0_DmyPoly1, Hit0_DmyPoly2, sameAttackJudgmentId
- E · NpcParam.xml · 263 campos incluindo reservas. Seleção → stamina, knockbackRate
- E · NpcThinkParam.xml · 80 campos incluindo reservas. Seleção → logicId, battleGoalID, BattleStartDist

## SDT · Sekiro\sekiro.exe · 5794815 · 1.6.0.0
- D · Movimento → MoveSpeedLevel, MoveDirection, MoveParam, RollingAngle, hknpCharacterProxy, CsHkCharacterProxy, hkbFootIkDriver, hkbFootIkModifier, hkaDefaultAnimatedReferenceFrame, hkbBlenderGenerator, hkbStateMachine, hkbClipGenerator, hkbTransitionEffect, hkbGetUpModifier, hkbHandIkModifier
- D · Combate → BehaviorParam, AtkParam_Pc, AtkParam_Npc, ToughnessParam, EquipParamWeapon, SuperArmor, SprjChrSuperArmorModule, GuardBreak, JustGuard, Deflect, HitEffectSeJustGuardParam, HitEffectSfxConceptJustGuardParam, HitEffectSfxParam, SpEffectParam
- D · IA → NpcThinkParam, NpcAiActionParam, GoalCommon, ComboAttack, ApproachTarget, SidewayMove, GetDist, IsInsideTarget, IsTargetGuard, GetHpRate, GetSpRate, GetRandam_Int, GetAttackPassedTime, GetEventRequest, IsInterupt, SetTimer, IsFinishTimer, AddSubGoal
- E · TAE/Defs/Character.xml · 185 entradas. Seleção → 1 AttackBehavior, 224 SetTurnSpeed, 236 RootMotionReduction, 300 ActivateJumpTableEarly, 305 ExtraSADurability_Multiplier, 706 ChrTurnSpeed_ForLock, 760 BoostRootMotionToReachTarget, 781 TurnLowerBody
- E · MoveParam.xml · 39 campos incluindo reservas. Seleção → analogMoveParamId, turn45Angle, turn90Angle
- E · BehaviorParam.xml · 13 campos incluindo reservas. Seleção → behaviorJudgeId, refId, stamina
- E · AtkParam.xml · 221 campos incluindo reservas. Seleção → hit0_Radius, knockbackDist_DirectHit, knockbackDist_Guard, knockbackDist_JustGuard, hit0_DmyPoly1, hit0_DmyPoly2, repelLostStamDamage, repelVictoryStamDamage_Attacker, repelLostStamDamage_Attacker, disableJustGuard_vsGuardAttribute0, disableJustGuard_vsGuardAttribute1
- E · NpcParam.xml · 352 campos incluindo reservas. Seleção → stamina, knockbackRate_vsPlayer_DirectHit, knockbackRate_vsPlayer_Guard, knockbackRate_vsPlayer_JustGuard, knockbackRate_vsEnemy_DirectHit, knockbackRate_vsEnemy_Guard, knockbackRate_vsEnemy_JustGuard
- E · NpcThinkParam.xml · 91 campos incluindo reservas. Seleção → logicId, battleGoalID, BattleStartDist
- E · AIAttackParam.xml · 47 campos incluindo reservas. Seleção → selectionTendency, shortRangeTendency, middleRangeTendency, farRangeTendency, outRangeTendency, deriveAttackId1, deriveAttackId16, comboExecDistance, comboExecRange
