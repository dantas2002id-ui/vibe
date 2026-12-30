$ErrorActionPreference='Stop'
'# PE e nomes detectados | leitura estática'
$r='C:\Program Files (x86)\Steam\steamapps\common'
foreach($g in 'DARK SOULS III\Game\DarkSoulsIII.exe','Sekiro\sekiro.exe','VRising\VRising.exe','NoRestForTheWicked\NoRestForTheWicked.exe','Hades II\Ship\Hades2.exe','Skyrim Special Edition\SkyrimSE.exe','D:\SteamLibrary\steamapps\common\Dragons Dogma 2\DD2.exe','D:\SteamLibrary\steamapps\common\Path of Exile 2\PathOfExileSteam.exe','D:\SteamLibrary\steamapps\common\Valheim\valheim.exe'){
 $path=if($g.StartsWith('D:')){$g}else{"$r\$g"}
 $a=[IO.File]::OpenRead($path)
 try{
 $pe=[System.Reflection.PortableExecutable.PEReader]::new($a,[System.Reflection.PortableExecutable.PEStreamOptions]::LeaveOpen)
 "- $([IO.Path]::GetFileName($path)) | $($pe.PEHeaders.CoffHeader.Machine) | CLR = $($pe.HasMetadata)"
 $pe.Dispose()
 if($g -match 'DarkSoulsIII|sekiro'){
 $a.Position=0
 $b=[byte[]]::new(1048576)
 $found=@{}
 $tail=''
 while(($n=$a.Read($b,0,$b.Length)) -gt 0){
 $s=$tail+[Text.Encoding]::ASCII.GetString($b,0,$n)
 foreach($key in 'AtkParam_Pc','AtkParam_Npc','BehaviorParam','NpcParam','EquipParamWeapon','SpEffectParam','CharaInitParam','Havok','hkbBehaviorGraph','hkaAnimation','hkx','.tae','.anibnd','TimeAct','EzState','Dantelion','Havok Physics','Havok Animation','GoalThink','NpcThinkParam','Havok Behavior','Havok Cloth','knockbackDist_JustGuard','JustGuard','JustGuardParam','GuardParam','Deflect','SuperArmor','Toughness','Rolling','RollWeight','LockOn','RootMotion','FootIk','hkbFootIkModifier','hkbCharacterControllerModifier','hkaDefaultAnimatedReferenceFrame','hkbClipGenerator','hkbBlenderGenerator','hkbStateMachine','hkbBehaviorGraphData','hkbFootIkDriver','hkbTransitionEffect','hkbEventDrivenModifier','hkbGetUpModifier','hkbHandIkModifier','hkbRigidBodyRagdollControlsModifier','hkbPoweredRagdollControlsModifier','hkbManualSelectorGenerator','hkbBehaviorReferenceGenerator','AIThink','ThinkParam','GOAL_COMMON','GoalCommon','LUA','Lua','SwordArtsParam','ActionButtonParam','EquipParamProtector','ThrowParam','BulletParam','AttackElementCorrectParam','DamageLevel','GameAreaParam','HitEffectSfxParam','HitEffectSeParam','ToughnessParam','Posture','GuardBreak','Deathblow','SpEffectVfxParam','ChrActionAbilityParam','ChrActionAbilityRateParam'){
 if(!$found[$key] -and ($s.Contains($key) -or $s.Contains(($key.ToCharArray() -join [char]0)))){$found[$key]=1}
 }
 $tail=$s.Substring([Math]::Max(0,$s.Length-80))
 }
 "  - Marcadores ASCII ou UTF16LE presentes entre os pesquisados → "+(($found.Keys|Sort-Object) -join ', ')
 }
 }finally{$a.Dispose()}
}

$r='C:\Program Files (x86)\Steam\steamapps\common'
foreach($g in 'VRising','NoRestForTheWicked'){
 $json=Get-Content -Raw -LiteralPath "$r\$g\${g}_Data\ScriptingAssemblies.json"|ConvertFrom-Json
 "- $g · ScriptingAssemblies.json → "+(($json.names -match 'Entities|ProjectM.*(Ability|Gameplay)|RenderPipelines|ShaderGraph|Moon.*Render') -join ', ')
}
$h=Get-ChildItem -LiteralPath "$r\Hades II\Content" -File -Recurse -Filter '*.lua'
foreach($k in 'TextLines','PlayOnce','RequiredTextLines','GameStateRequirements','Portrait','VoiceLines'){
 "- Hades II · Content · Lua com marcador $k → "+@($h | Select-String -SimpleMatch -Pattern $k -List).Count
}
$v=[IO.File]::OpenRead('D:\SteamLibrary\steamapps\common\Valheim\valheim_Data\Managed\assembly_valheim.dll')
try{
 $p=[System.Reflection.PortableExecutable.PEReader]::new($v)
 $reader=[System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($p)
 $names=foreach($t in $reader.TypeDefinitions){$reader.GetString($reader.GetTypeDefinition($t).Name)}
 "- Valheim · tipos presentes na assembly_valheim.dll → "+(($names -match '^(Character|Player|GameCamera|FootStep|EnvMan|ZoneSystem|Heightmap|ClutterSystem|TerrainComp|ZNetView)$') -join ', ')
}finally{$v.Dispose()}
