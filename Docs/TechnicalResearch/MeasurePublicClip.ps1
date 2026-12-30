# Silent public GIF, in memory only. Requires an explicit request and network access.
param([switch]$ReadPublicClip)
if(!$ReadPublicClip){throw 'Use -ReadPublicClip for the authorized public comparison.'}
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$url='https://media1.tenor.com/m/1FJpKlJE9hoAAAAC/sekiro-parry.gif'
$bytes=[byte[]](Invoke-WebRequest -Uri $url -TimeoutSec 15).Content
$im=[Drawing.Image]::FromStream([IO.MemoryStream]::new($bytes))
$dim=[Drawing.Imaging.FrameDimension]::Time
$n=$im.GetFrameCount($dim)
$dur=$im.GetPropertyItem(20736).Value
$digest=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
if($digest -ne 'DA0CC271C41C327E14B3E5FCFDAA36F2B9D74641F224F862D3B99E7DCB65883D'){throw 'Public clip changed'}
$counts=@()
$t=0
for($i=0;$i -lt $n;$i++){
 [void]$im.SelectActiveFrame($dim,$i)
 $k=0
 for($y=153;$y -lt 380;$y+=4){for($x=80;$x -lt 425;$x+=4){
  $c=$im.GetPixel($x,$y)
  if($c.R -gt 175 -and [int]$c.R-[int]$c.B -gt 55){$k++}
 }}
 $counts+=[pscustomobject]@{Frame=$i;Ms=$t;Score=$k}
 $t+=[bitconverter]::ToInt32($dur,$i*4)*10
}
$im.Dispose()
foreach($limit in 100,125,175){
 $on=$false
 $r=foreach($c in $counts){
  if($c.Score -ge $limit -and !$on){$c}
  $on=$c.Score -ge $limit
 }
 $gap=for($i=2;$i -lt $r.Count;$i++){$r[$i].Ms-$r[$i-1].Ms}
 "Threshold $limit, ms $($r.Ms -join ', '), intervals from second flash $($gap -join ', ')"
}

