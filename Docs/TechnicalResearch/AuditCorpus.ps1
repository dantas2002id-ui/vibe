$ErrorActionPreference="Stop"
Push-Location "$PSScriptRoot/../.."
try {
 $files=@(Get-Item README.md,AGENTS.md)+@(Get-ChildItem Memory,Planning,Assets,Docs,Tools/CharacterLab -Recurse -File -Include *.cs,*.md,*.ps1,*.shader,*.hlsl,*.py|Where-Object FullName -notmatch 'LocalReadOnly|SourceInventory.csv')
 $hist=git ls-tree -r --name-only HEAD
 $report=foreach($file in $files){
  $path=[IO.Path]::GetRelativePath((Get-Location).Path,$file.FullName).Replace('\','/')
  $s=[IO.File]::ReadAllText($file.FullName)
  $state='local'
  if($path -cin $hist){
   $old=git show "HEAD:$path"
   $state=if(($old -join "`n").TrimEnd() -ceq ($s.Replace("`r","")).TrimEnd()){'igual'}else{'alterado'}
  }
  [pscustomobject]@{Path=$path;Base=$state;Lines=($s -split "`n").Length;Explicit=[regex]::Matches($s,'(?i)\b(TODO|FIXME|HACK|WIP)\b').Count;Open=[regex]::Matches($s,'(?m)^- \[ \]').Count;SHA256=(Get-FileHash $file.FullName).Hash}
 }
 $report|Sort-Object Path|Export-Csv -NoTypeInformation "$PSScriptRoot/SourceInventory.csv"
 $report|Group-Object Base|Select-Object Name,Count
} finally {Pop-Location}
