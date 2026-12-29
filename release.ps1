$ErrorActionPreference = "Stop"

$apiRoot = $PSScriptRoot
$parentRoot = Split-Path -Parent $apiRoot
$svcRoot = Join-Path $parentRoot "svc-fab"
$amnRoot = Join-Path $parentRoot "amn-fab"
$pwaRoot = Join-Path $parentRoot "pwa-fab"

# Each folder tags its images with its own branch. With different tags, svc-fab, amn-fab
# and pwa-fab would run an older API image instead of the one built here.
$tagScript = Join-Path $parentRoot "scripts/tag.ps1"
$tags = [ordered]@{}
foreach ($root in $apiRoot, $svcRoot, $amnRoot, $pwaRoot) {
	$tags[(Split-Path -Leaf $root)] = & $tagScript -Repo $root
}
if (@($tags.Values | Select-Object -Unique).Count -ne 1) {
	$list = ($tags.GetEnumerator() | ForEach-Object { "$($_.Key) is '$($_.Value)'" }) -join ", "
	throw "FAB_TAG differs between folders: $list. Check out the same branch in all of them, then run this again."
}

# Build ghcr.io/farabank/api-local:<tag>.
Push-Location $apiRoot
try {
	& (Join-Path $apiRoot "docker.ps1")
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}

# svc-fab's fab_api builds api-go on the local image (FAB_IMAGES_SUFFIX=local).
Push-Location $svcRoot
try {
	& (Join-Path $svcRoot "recompose.ps1") -c fab_api
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}

# amn-fab's stack runs the api-go image built above.
Push-Location $amnRoot
try {
	& (Join-Path $amnRoot "recompose.ps1")
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}

# pwa-fab's stack runs the api-go image built above.
Push-Location $pwaRoot
try {
	& (Join-Path $pwaRoot "recompose.ps1")
	if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
	Pop-Location
}
