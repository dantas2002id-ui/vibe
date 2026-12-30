# Run from this directory in PowerShell 7. Output to pipeline only.
$ErrorActionPreference='Stop'
'# Inventário local | evidência direta'
"Coleta $(Get-Date -Format yyyy-MM-dd) com PowerShell $($PSVersionTable.PSVersion). Caminhos relativos a common por biblioteca. Extensões mais frequentes e amostras de nomes. Bytes são tamanhos de arquivos. Versão PE pode divergir da versão comercial. Sem execução."
foreach($r in 'C:\Program Files (x86)\Steam\steamapps','D:\SteamLibrary\steamapps'){
 foreach($m in Get-ChildItem -LiteralPath $r -Filter 'appmanifest_*.acf'){
 $id=$m.BaseName.Split('_')[1]
 if($id -notin '374320','814380','489830','1604030','1371980','2054970','1145350','2694490','892970'){continue}
 $s=Get-Content -LiteralPath $m.FullName -Raw
 $d=[regex]::Match($s,'"installdir"\s+"([^"]+)"').Groups[1].Value
 if($d -match '[\\/:]|^\.\.?$'){throw 'invalid path'}
 $dir="$r\common\$d"
 if((Get-Item -LiteralPath $dir).LinkType){throw 'link'}
 $f=@(Get-ChildItem -LiteralPath $dir -Recurse -File -Attributes !ReparsePoint)
 ""
 "## $d | $($r[0]) | $($m.Name) | build $([regex]::Match($s,'"buildid"\s+"(\d+)"').Groups[1].Value)"
 ""
 "- Pastas na raiz: "+((Get-ChildItem -LiteralPath $dir -Directory).Name -join ', ')
 "- $($f.Count) arquivos: "+(($f | Group-Object Extension | Sort-Object Count -Descending | Select-Object -First 14 | ForEach-Object {"$($_.Name) × $($_.Count)"}) -join ', ')
 foreach($i in $f | Where-Object Name -Match '^(DarkSoulsIII|sekiro|SkyrimSE|VRising|NoRestForTheWicked|DD2|Hades2?|PathOfExile.*|valheim)\.exe$|^(UnityPlayer|GameAssembly|Unity.Entities|ProjectM|assembly_valheim)\.dll$|^global-metadata.dat$|^Skyrim.esm$|\.bh[ d]$|\.bdt$|^pack.dat$'){
 $a=[IO.File]::OpenRead($i.FullName)
 try{$buf=[byte[]]::new(4);$n=$a.Read($buf,0,4)}finally{$a.Dispose()}
 $v=if($i.Extension -in '.exe','.dll'){$i.VersionInfo.FileVersion}
 "- $($i.FullName.Substring($dir.Length+1)) | $($i.Length) | $([Convert]::ToHexString($buf,0,$n)) | $v"
 }
 foreach($pattern in '\.(ini|cfg|config|json|toml)$','\.(pak|bsa|ggpk|bundle|lua|assets|bank)$','\.dll$'){
 "- Amostra $pattern → "+(($f | Where-Object Name -Match $pattern | Select-Object -First 6 | ForEach-Object {$_.FullName.Substring($dir.Length+1)}) -join ', ')
 }
 }
}
