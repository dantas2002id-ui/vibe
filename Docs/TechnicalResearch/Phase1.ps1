$ErrorActionPreference='Stop'
$assets='../../Tools/Smithbox-3.0.0/app/Assets'
$steam='C:\Program Files (x86)\Steam\steamapps'
'# Fase 1 | comparação de marcadores'
'D = presença literal no PE. E = esquemas comunitários do Smithbox 3.0.0. Omitidos termos sem correspondência. Substrings não provam execução, parâmetros ativos ou tempos. Nenhum conteúdo de pacote lido.'
foreach($g in 'DS3','SDT'){
 $id,$path=if($g -eq 'DS3'){'374320','DARK SOULS III\Game\DarkSoulsIII.exe'}else{'814380','Sekiro\sekiro.exe'}
 $build=[regex]::Match((Get-Content -Raw -LiteralPath "$steam\appmanifest_$id.acf"),'"buildid"\s+"(\d+)"').Groups[1].Value
 $file=Get-Item -LiteralPath "$steam\common\$path"
 ""
 "## $g · $path · $build · $($file.VersionInfo.FileVersion)"
 $keys=@{
 'Movimento'='MoveSpeedLevelReal MoveSpeedLevel MoveDirection MoveParam RollingAngleReal RollingAngle W_RollingMedium W_RollingLight W_RollingHeavy W_Damage W_GuardBreak W_GuardDamage W_SABreak W_DeathStart SPEED_ENABLE_JUMP hknpCharacterProxy CsHkCharacterProxy hkbFootIkDriver hkbFootIkModifier hkaDefaultAnimatedReferenceFrame hkbBlenderGenerator hkbStateMachine hkbClipGenerator hkbTransitionEffect hkbGetUpModifier hkbHandIkModifier'
 'Combate'='BehaviorParam AtkParam_Pc AtkParam_Npc ToughnessParam EquipParamWeapon SuperArmor SprjChrSuperArmorModule GuardBreak JustGuard Deflect HitEffectSeJustGuardParam HitEffectSfxConceptJustGuardParam HitEffectSfxParam SpEffectParam AttackBehavior SetTurnSpeed RootMotionReduction'
 'IA'='NpcThinkParam AIAttackParam AiAttackParam NpcAiActionParam GoalCommon GOAL_COMMON AttackTunableSpin ComboAttack ComboRepeat ComboFinal ComboTunableSpin ApproachTarget SidewayMove GetDist IsInsideTarget IsTargetGuard IsTargetAttack IsTargetParry GetHpRate GetSpRate GetRandam_Int GetAttackPassedTime GetAttackPassedTimeSec GetEventRequest IsInterupt RegisterInterrupt SetTimer IsFinishTimer AddSubGoal GetBattleState IsTargetGuardBroken GetTargetChrId'
 }
 $a=[IO.File]::OpenRead($file.FullName)
 $found=@{}
 try{
 $b=[byte[]]::new(4194304)
 $tail=''
 while(($n=$a.Read($b,0,$b.Length)) -gt 0){
 $s=$tail+[Text.Encoding]::ASCII.GetString($b,0,$n)
 foreach($key in ($keys.Values -split ' ')){
 if(!$found[$key] -and ($s.Contains($key) -or $s.Contains(($key.ToCharArray() -join [char]0)))){$found[$key]=1}
 }
 $tail=$s.Substring([Math]::Max(0,$s.Length-128))
 }
 }finally{$a.Dispose()}
 foreach($k in 'Movimento','Combate','IA'){"- D · $k → "+(($keys[$k] -split ' '|Where-Object {$found[$_]}) -join ', ')}
 $tae=([xml](Get-Content -Raw "$assets/TAE/$g/Defs/Character.xml")).action_template.action
 "- E · TAE/Defs/Character.xml · $($tae.Count) entradas. Seleção → "+(($tae|Where-Object id -In 1,224,236,300,305,706,760,781|ForEach-Object {"$($_.id) $($_.name)"}) -join ', ')
 foreach($t in 'MoveParam','BehaviorParam','AtkParam','NpcParam','NpcThinkParam','AIAttackParam'){
 $p="$assets/PARAM/$g/Defs/$t.xml"
 if(Test-Path $p){
 $fields=([xml](Get-Content -Raw $p)).SelectNodes('//Field').Def
 "- E · $t.xml · $($fields.Count) campos incluindo reservas. Seleção → "+(($fields -replace '^\w+ | =.*$','' -match '^(turn45Angle|turn90Angle|analogMoveParamId|behaviorJudgeId|refId|stamina|hit0_Radius|hit0_DmyPoly[12]|sameAttackJudgmentId|knockbackDist_.*|disableJustGuard.*|repel.*|knockbackRate.*|logicId|battleGoalID|BattleStartDist|deriveAttackId(1|16)|comboExec.*|.*Tendency)$') -join ', ')
 }
 }
}
