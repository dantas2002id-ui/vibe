param([switch]$Generate)
$ErrorActionPreference="Stop"
$tools=(Resolve-Path "$PSScriptRoot/../../../.tools/cinza").Path
$exe="$tools/blender-4.5.18-windows-x64/blender.exe"
$profile="$tools/profile"
$env:BLENDER_USER_RESOURCES=$profile
$env:BLENDER_USER_CONFIG="$profile/config"
$env:BLENDER_USER_EXTENSIONS="$profile/extensions"
if($Generate){
    & $exe -b --disable-autoexec --python-exit-code 1 -P "$PSScriptRoot/Field.py"
    if($LASTEXITCODE){throw "Blender $LASTEXITCODE"}
}else{
    & $exe --disable-autoexec
}

