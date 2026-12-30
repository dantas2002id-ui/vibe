param([string]$Run='Surface')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$dir="$PSScriptRoot/ComparativeResults"
$all=Import-Csv "$dir/Surface.csv"
if($all.Count -ne 288){throw 'render sample count'}
$regions=[ordered]@{face=315,143,30,35;vest=294,221,17,78;cloth=254,231,16,27;blade=159,273,5,5;trouser=341,376,18,50;hilt=290,375,30,25;floor=438,412,86,64}
$report=foreach($index in 0..11){
 $mode=$index%6
 $sun=[math]::Floor($index/6)
 $rows=@($all|Where-Object {$_.mode -eq $mode -and $_.reverse -eq $sun})
 if($rows.Count -ne 24 -or ($rows|Where-Object {[double]$_.driftMm -gt .01})){throw 'pose or sample count'}
 $times=@($rows|ForEach-Object {[double]$_.cpuRenderMs}|Sort-Object)
 $image=[System.Drawing.Bitmap]::new((Resolve-Path "$PSScriptRoot/../../Logs/Material$index.png").Path)
 try{
  foreach($region in $regions.Keys){
   $x,$y,$w,$h=$regions[$region]
   $sum=$square=$clipped=0
   for($u=$x;$u -lt $x+$w;$u++){for($v=$y;$v -lt $y+$h;$v++){
    $c=$image.GetPixel($u,$v)
    $l=.2126*$c.R+.7152*$c.G+.0722*$c.B
    $sum+=$l;$square+=$l*$l
    if($c.R -eq 255 -or $c.G -eq 255 -or $c.B -eq 255){$clipped++}
   }}
   $mean=$sum/($w*$h)
   [pscustomobject]@{mode=$mode;sun=$sun;region=$region;mean=[math]::Round($mean,2);sd=[math]::Round([math]::Sqrt([math]::Max(0,$square/($w*$h)-$mean*$mean)),2);clip=$clipped;median=[math]::Round(($times[11]+$times[12])/2,3);p95=[math]::Round($times[22],3)}
  }
 }finally{$image.Dispose()}
}
$report|Export-Csv "$dir/${Run}Readout.csv"
$report|Where-Object region -eq 'face'|Format-Table

