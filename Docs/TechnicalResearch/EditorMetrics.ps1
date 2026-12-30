# Shared Smithbox readers. The only outputs are numbers and short labels.
function Format-Number([double]$x){
 $x.ToString('0.###',[cultureinfo]::InvariantCulture)
}
function Read-Group([string]$actor){
 $path="chr\$actor.anibnd.dcx"
 $bundle=[SoulsFormats.BND4]::Read($p.VFS.VanillaFS.GetFile($path).GetData())
 foreach($file in $bundle.Files|Where-Object Name -like '*.tae'){
  [pscustomobject]@{Key=[IO.Path]::GetFileNameWithoutExtension($file.Name);File=$file}
 }
}
function Read-Timeline($entry){
 [SoulsFormats.TAE]::Read($entry.File.Bytes)
}
function Read-Events($anim){
 foreach($ev in $anim.Events){
  if($ev.Type -notin 0,1,67,225,795){continue}
  $raw=$ev.GetParameterBytes($false)
  $value=if($ev.Type -eq 1){[BitConverter]::ToInt32($raw,8)}else{[BitConverter]::ToInt32($raw,0)}
  $condition=if($ev.Type -eq 0){[BitConverter]::ToInt16($raw,14)}else{0}
  [pscustomobject]@{Type=$ev.Type;Key=$value;Condition=$condition;Start=[Math]::Round(60*$ev.StartTime,3);Stop=[Math]::Round(60*$ev.EndTime,3)}
 }
}
function Values-For($row,[string]$fields){
 if(!$row){throw "Missing row for $fields"}
 ($fields.Split(' ')|ForEach-Object {
  $cell=$row[$_]
  if($null -eq $cell){throw "Missing field $_"}
  Format-Number $cell.Value
 }) -join ' | '
}
function Event-Span($events,$type,$key){
 (($events|Where-Object {$_.Type -eq $type -and $_.Key -eq $key}|Sort-Object Start|ForEach-Object {"$($_.Start)–$($_.Stop)"}) -join ', ')
}
function First-Frame($events,$key){
 ($events|Where-Object {$_.Type -eq 0 -and $_.Key -eq $key}|Sort-Object Start|Select-Object -First 1).Start
}
