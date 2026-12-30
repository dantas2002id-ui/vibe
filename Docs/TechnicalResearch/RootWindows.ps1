$ErrorActionPreference='Stop'
. "$PSScriptRoot/ReadEditor.ps1" DS3
. "$PSScriptRoot/EditorMetrics.ps1"
$tae=Read-Timeline (Read-Group c0000|Where-Object Key -eq 'a00')
[void][Reflection.Assembly]::LoadFrom("$app/Libs/Havok.Files.dll")
$profile=[Havok.Files.HavokFile].GetMethod('Read').GetParameters()[1].ParameterType::DS3
$pack=[SoulsFormats.BND4]::Read($p.VFS.VanillaFS.GetFile('chr\c0000_a00_hi.anibnd.dcx').GetData())
$rows=foreach($an in $tae.Animations|Where-Object {($_.ID -ge 27100 -and $_.ID -le 27127) -and $_.ID%10 -lt 8}){
 $id=$an.ID
 $entry=$pack.Files|Where-Object Name -like "*a000_0$id.hkx"|Select-Object -First 1
 if(!$entry){Write-Host "No HKX $id";continue}
 $doc=[Havok.Files.HavokFile]::Read($entry.Bytes.ToArray(),$profile,$null)
 $ref=$doc.Objects|Where-Object {$_.GetType().Name -eq 'hkaDefaultAnimatedReferenceFrame'}
 if(!$ref -or $ref.SampleCount -lt 2){continue}
 $s=$ref.m_referenceFrameSamples
 $dt=$ref.Duration/($s.Count-1)
 $ev=@(Read-Events $an)
 $stop=($ev|Where-Object {$_.Type -eq 0 -and $_.Key -eq 8 -and $_.Condition -eq 0}|Select-Object -First 1).Stop
 $move=First-Frame $ev 11
 $roll=First-Frame $ev 26
 if(!$stop -or !$move -or !$roll){throw "Missing $id"}
 $path=0.;$peak=0.;$peakMs=0.;$points=@(0.)
 for($i=1;$i -lt $s.Count;$i++){
  $delta=$s[$i]-$s[$i-1]
  $step=[Math]::Sqrt($delta.X*$delta.X+$delta.Z*$delta.Z)
  if($step/$dt -gt $peak){$peak=$step/$dt;$peakMs=1000*($i-.5)*$dt}
  $path+=$step;$points+=$path
 }
 if($path -le .01){continue}
 $rec=[ordered]@{Id=$id;Path=Format-Number $path;Peak=Format-Number $peak;PeakMs=Format-Number $peakMs}
 foreach($key in 'Stop','Roll','Move'){
  $frame=Get-Variable $key -ValueOnly
  $u=$frame/(60*$dt)
  $j=[int][Math]::Floor($u)
  if($j -ge $points.Count-1){throw "Out of range $id"}
  $rec[$key+'Ms']=Format-Number ($frame*1000/60)
  $rec[$key+'Pct']=Format-Number (100*($points[$j]+($u-$j)*($points[$j+1]-$points[$j]))/$path)
  $rec[$key+'Speed']=Format-Number (($points[$j+1]-$points[$j])/$dt)
 }
 [pscustomobject]$rec
}
if(!$rows){throw 'Empty'}
$rows|Sort-Object Id|Export-Csv "$PSScriptRoot/ComparativeResults/RootWindows.csv"
Write-Host "Measured $($rows.Count)"
