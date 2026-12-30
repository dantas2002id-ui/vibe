$ErrorActionPreference='Stop'
$steamRoot='C:\Program Files (x86)\Steam\steamapps\common'
foreach($g in 'DARK SOULS III','Sekiro'){
 $dir=Join-Path $steamRoot $g
 foreach($i in Get-ChildItem -LiteralPath $dir -File -Recurse -Attributes !ReparsePoint|Sort-Object FullName){
 [PSCustomObject]@{Path=$i.FullName.Substring($steamRoot.Length+1);Size=$i.Length;Time=$i.LastWriteTimeUtc.Ticks;Hash=if($i.Extension -in '.bdt','.bhd','.dat'){(Get-FileHash -LiteralPath $i.FullName).Hash}else{''}}
 }
}
