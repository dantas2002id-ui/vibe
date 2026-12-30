# Use a fresh PowerShell 7.7 process from this folder. No editor Save or project import.
param([ValidateSet('DS3','SDT')]$Game='DS3')
$ErrorActionPreference='Stop'
$app=(Resolve-Path "$PSScriptRoot/../../Tools/Smithbox-3.0.0/app").Path
$folder="$PSScriptRoot/LocalReadOnly/$Game"
[void][IO.Directory]::CreateDirectory($folder)
[Environment]::CurrentDirectory=$app
[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',"$app\")
[void][Reflection.Assembly]::LoadFrom("$app/Libs/Smithbox.Program.dll")
[StudioCore.Application.CFG]::Current=[StudioCore.Application.CFG]::new()
[StudioCore.Application.CFG]::Current.Project.Project_Enable_Automatic_Save=$false
$p=[StudioCore.Application.ProjectEntry]::new()
$d=[StudioCore.Application.ProjectDescriptor]::new()
$d.ProjectName="Research-$Game"
$d.ProjectPath=[IO.Path]::GetFullPath($folder)
$d.ProjectType=$Game
$d.DataPath='C:\Program Files (x86)\Steam\steamapps\common\'+$(if($Game -eq 'DS3'){'DARK SOULS III\Game'}else{'Sekiro'})
if($Game -eq 'SDT'){
 $lib=Join-Path $d.DataPath 'oo2core_6_win64.dll'
 $native=[Runtime.InteropServices.NativeLibrary]::Load($lib)
}
$d.EnableParamEditor=$true
$p.Descriptor=$d
$p.Handler=[StudioCore.Application.ProjectEditorHandler]::new($p)
$p.Locator=[StudioCore.Application.ProjectFileLocator]::new($p)
$p.VFS=[StudioCore.Application.ProjectVFS]::new($p)
$data=[StudioCore.Editors.ParamEditor.ParamData]::new($p)
$p.Handler.ParamData=$data
$defs=$data.SetupParamDefs().GetAwaiter().GetResult()
Write-Host "Definitions: $defs $($data.ParamDefs.Count)"
$p.VFS.Initialize()
$bank=[StudioCore.Editors.ParamEditor.ParamBank]::new('Vanilla',$p,$p.VFS.VanillaFS)
$data.VanillaBank=$bank
if($Game -eq 'SDT'){[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',($d.DataPath+'\'))}
try{$ok=$bank.Load().GetAwaiter().GetResult()}finally{[AppContext]::SetData('APP_CONTEXT_BASE_DIRECTORY',"$app\")}
Write-Host "Read: $ok $($bank.Params.Count)"
if(!$bank.Params.Count){throw 'No parameter data'}
