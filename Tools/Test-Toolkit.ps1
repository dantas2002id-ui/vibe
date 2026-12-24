$ErrorActionPreference = 'Stop'
$root = Resolve-Path "$PSScriptRoot/../../.tools/cinza"
$cli = Join-Path $PSScriptRoot 'game-dev.cmd'
foreach ($workflow in 'generic-capture','asset-inspect','asset-package','blender-normalize') {
    $report = & $cli doctor --workflow $workflow --json | ConvertFrom-Json
    if ($LASTEXITCODE -ne 0 -or !$report.ok) { throw "Falhou $workflow" }
    Write-Output "OK $workflow"
}
foreach ($file in 'sample.glb','normalized.glb') {
    $path = Join-Path $root $file
    $mesh = & $cli asset inspect $path --json | ConvertFrom-Json
    if ($LASTEXITCODE -ne 0 -or !$mesh.ok -or $mesh.data.triangleCount -ne 12) { throw "Geometria inesperada em $file" }
    $check = & $cli asset validate $path --json | ConvertFrom-Json
    if ($LASTEXITCODE -ne 0 -or !$check.data.passed) { throw "Falha na validação de $file" }
    Write-Output "OK $file - 12 triangulos"
}
