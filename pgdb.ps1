$ErrorActionPreference = "Stop"

$scripts = Join-Path (Split-Path -Parent $PSScriptRoot) "scripts"
$catTag = & (Join-Path $scripts "tag.ps1") -Repo $PSScriptRoot
$savedCatTag = $env:CAT_TAG
$env:CAT_TAG = $catTag

Write-Host $env:CAT_TAG

try {
	Push-Location $PSScriptRoot
	try {
		docker compose rm -sfv pgdb
		if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
		docker compose up -d
		if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
	}
	finally {
		Pop-Location
	}
}
finally {
	$env:CAT_TAG = $savedCatTag
}
