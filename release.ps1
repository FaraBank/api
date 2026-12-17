$ErrorActionPreference = "Stop"

$apiRoot = $PSScriptRoot
$parentRoot = Split-Path -Parent $apiRoot
$svcRoot = Join-Path $parentRoot "svc-fab"
$kmpRoot = Join-Path $parentRoot "kmp-fab"
$mauiRoot = Join-Path $parentRoot "maui-fab"
$amnRoot = Join-Path $parentRoot "admin-fab"

Push-Location $apiRoot
try {
	& (Join-Path $apiRoot "docker.ps1")
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}

Push-Location $svcRoot
try {
	& (Join-Path $svcRoot "recompose.ps1") -c fab_api
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}

Push-Location $kmpRoot
try {
	& (Join-Path $kmpRoot "recompose.ps1")
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}

Push-Location $mauiRoot
try {
	& (Join-Path $mauiRoot "recompose.ps1")
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}

Push-Location $amnRoot
try {
	& (Join-Path $amnRoot "recompose.ps1")
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}
