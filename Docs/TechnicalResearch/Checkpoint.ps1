param([ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Name='FieldReview')
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$file="$PSScriptRoot/Checkpoints/$Name.zip"
if((Test-Path $file) -or (Test-Path "$file.sha256")){throw 'Archive already exists'}
& "$PSScriptRoot/VerifyCurrent.ps1" | Out-Null
$zip=[IO.Compression.ZipFile]::Open($file,'Create')
function Add-EvidenceFile([string]$path){
 $full=(Resolve-Path -LiteralPath $path).Path
 $relative=[IO.Path]::GetRelativePath($root,$full).Replace([char]92,[char]47)
 if($relative.StartsWith('..')){throw 'Out of project'}
 [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$full,$relative)|Out-Null
}
try{
 foreach($folder in 'ComparativeResults','Experiments'){
  Get-ChildItem "$PSScriptRoot/$folder" -File -Recurse|ForEach-Object {Add-EvidenceFile $_.FullName}
 }
 foreach($tool in 'VerifyCurrent','VerifyContact','VerifySession','VerifyArena','AnalyzeArc'){Add-EvidenceFile "$PSScriptRoot/$tool.ps1"}
 foreach($tool in 'CompareSlip','CompareDuel','JointAudit','StrideAudit','TurnAudit','FitArc','Crossings','ClockAudit','FlurryAudit','ExternalAudit','QueueAudit','CancelAudit','RollAudit','EffectAudit','AbilityAudit','CrossingAudit','DialogueContract','FlexAudit','MirrorAudit','AimAudit','HipAudit','LateralAudit','FreeAudit','TerrainAudit','ParryAudit','ProtectionAudit','GuardAudit','PursuitAudit','HoldoutAudit','EncounterAudit','RangeAudit','MemoryAudit','RushAudit','MatchedAudit','DescentAudit','SupportAudit','BoundaryAudit','ReadinessAudit','TurnStudy','FootTravel','SeriesAudit','ReachAudit','CadenceAudit','StrikeClockAudit','FringeAudit','OnsetAudit','MovingAudit','BoundsAudit','MicroAudit','VariableAudit','DeadlineAudit','RepeatAudit','SwitchAudit','TurnRateAudit','SwitchComparison','PairClockAudit','RetreatAudit','MeshCheckAudit','BootReport'){Add-EvidenceFile "$PSScriptRoot/$tool.cjs"}
 foreach($doc in 'ResearchProgress.md','ResearchBacklog.md','ResearchIndex.md','EvidenceRegistry.md','Checkpoints/README.md'){Add-EvidenceFile "$PSScriptRoot/$doc"}
 foreach($src in 'Editor/FieldSeries.cs','Editor/FieldReview.cs','Editor/FieldSlip.cs','FieldLab/FieldFree.cs','FieldLab/FieldMotion.cs','FieldLab/FieldPlan.cs','ResearchRoute.cs','ResearchArena.cs','ResearchProtection.cs','ResearchPursuit.cs','ResearchEncounters.cs','ResearchCadence.cs','ResearchStrikeClock.cs','ResearchVariable.cs','ResearchDeadline.cs','ResearchRepeat.cs','ResearchPairClock.cs','BossTactics.cs','Defense.cs','SpellAwareness.cs','Brawl.cs','Duel.cs','EnemyReactions.cs','ResearchParry.cs','ResearchTiming.cs','ResearchBlade.cs','ResearchRecovery.cs','Editor/DuelResearch.cs','Editor/EffectResearch.cs','Editor/Afterglow.shader','ResearchEffects.cs','CrossingLab.cs','Editor/CrossingCheck.cs','Editor/Vigil.shader','Editor/AbilityLab/AbilityStudy.cs','Editor/AbilityLab/Study.json','Editor/AbilityLab/StudyChecks.cs'){
  Add-EvidenceFile "$root/Assets/$src"
  Add-EvidenceFile "$root/Assets/$src.meta"
 }
 foreach($i in 6304,6305,6306,6307,6504,6505,6506,6507,6309,6310,6509,6510){Add-EvidenceFile "$root/Logs/Support$i.png"}
 foreach($i in 0..11){
  Add-EvidenceFile "$root/Logs/Material$i.png"
  Add-EvidenceFile "$root/Logs/ReverseMaterial$i.png"
 }
 foreach($log in 'ResearchPrecision','FieldLow','FieldOnline','FieldHigh','FieldControl','FieldDuel','FieldBalance','FieldBalanceLow','FieldBalanceHigh','FieldSlip','FieldPlan','SurfaceStudy','SurfaceReverse','Ability','Crossing','Effects','FieldCheck','FieldCheckBase','FieldCheckSlow','FieldMirror','FieldMirrorHigh','FieldMirrorLow','FieldFree','FieldFreeLow','FieldFreeHigh','FieldTerrain','FieldTerrainLow','FieldTerrainHigh','FieldCheckFree','FieldProtection','FieldParry','FieldTiming','FieldPursuit','FieldHoldout','FieldEncounters','FieldMatched','FieldBoundary','FieldSettleLow','FieldSettle','FieldSettleHigh','FieldDescentLow','FieldDescent','FieldDescentHigh','FieldArcTerrainLow','FieldArcTerrain','FieldArcTerrainHigh','FieldArcFreeLow','FieldArcFree','FieldArcFreeHigh','FieldEdgeTerrainLow','FieldEdgeTerrain','FieldEdgeTerrainHigh','FieldEdgeFreeLow','FieldEdgeFree','FieldEdgeFreeHigh','FieldAltBaseLow','FieldAltBase','FieldAltBaseHigh','FieldAltEdgeLow','FieldAltEdge','FieldAltEdgeHigh','FieldAltLaneLow','FieldAltLane','FieldAltLaneHigh','FieldAltPivotLow','FieldAltPivot','FieldAltPivotHigh','FieldAltGuideLow','FieldAltGuide','FieldAltGuideHigh','FieldAltSweepLow','FieldAltSweep','FieldAltSweepHigh','FieldAltCurveLow','FieldAltCurve','FieldAltCurveHigh','FieldAltMarginLow','FieldAltMargin','FieldAltMarginHigh','FieldRevBaseLow','FieldRevBase','FieldRevBaseHigh','FieldRevMarginLow','FieldRevMargin','FieldRevMarginHigh','FieldAltBlendLow','FieldAltBlend','FieldAltBlendHigh','FieldAltLandingLow','FieldAltLanding','FieldAltLandingHigh','FieldAltWindowLow','FieldAltWindow','FieldAltWindowHigh','FieldAltToeLow','FieldAltToe','FieldAltToeHigh','FieldAltPlantLow','FieldAltPlant','FieldAltPlantHigh','FieldAltRampLow','FieldAltRamp','FieldAltRampHigh','FieldRevToeLow','FieldRevToe','FieldRevToeHigh','FieldPreviewReference','FieldPreviewLanding','FieldSeries','FieldRefine','FieldTimingStudy','FieldValidation','FieldPreviewCoast','FieldPreviewReserve','FieldReachStudy','FieldCadence','FieldStrikeClock','FieldFringe','FieldOnset','FieldMovingContact','FieldBounds','FieldRampContact','FieldMicro','FieldVariable','FieldDeadline','FieldRepeat','FieldSwitchback','FieldTurnRate','FieldCorridor','FieldFootprint','FieldPairClock','FieldPairFine','FieldRetreat','FieldRim','FieldSpace','FieldEdgeOnly','FieldMeshCheck','FieldBootAxis','FieldActualBoot','FieldZigzag','FieldFlexBoot','FieldExchange','FieldTravelBudget','FieldBudgetBack','PreviewZigzag','PreviewBudget','FieldPassBoot'){
  $line=Select-String -Path "$root/Logs/$log.log" -Pattern '^(SLIP|SURFACE|ABILITY|CROSSING|EFFECT|RESEARCH|REVIEW|FREE|PROTECTION|PARRY|TIMING|CONTROLS|PURSUIT|HOLDOUT|ENCOUNTER|MEMORY|RUSH|PATHS|OBSERVED|MATCHED|BOUNDARY|SERIES|LANDING|CADENCE|STRIKECLOCK|FRINGE|ONSET|MOVING|BOUNDS|RAMPTEST|MICRO|VARIABLE|DEADLINE|REPEAT|PAIRCLOCK|PAIRFINE|RETREAT|RIM|SPACE|EDGEONLY) PASS\b'
  if(!$line){throw $log}
  $entry=$zip.CreateEntry("Logs/$log.log")
  $writer=[IO.StreamWriter]::new($entry.Open())
  try{foreach($match in $line){$writer.WriteLine($match.Line)}}finally{$writer.Dispose()}
 }
}finally{$zip.Dispose()}
(Get-FileHash $file).Hash|Set-Content "$file.sha256"
Get-Item $file|Select-Object Name,Length
