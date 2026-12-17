$ErrorActionPreference = "Stop"

$scripts = Join-Path (Split-Path -Parent $PSScriptRoot) "scripts"
$null = @( & (Join-Path $scripts "env.ps1") -Repo $PSScriptRoot )
$null = @( & (Join-Path $scripts "secrets.ps1") -Repo $PSScriptRoot )
$fabTag = & (Join-Path $scripts "tag.ps1") -Repo $PSScriptRoot
$savedFabTag = $env:FAB_TAG
$env:FAB_TAG = $fabTag

Write-Host $env:FAB_TAG

try {
	Push-Location $PSScriptRoot
	try {
		docker compose -f compose.yml up -d --remove-orphans
		if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
	}
	finally {
		Pop-Location
	}
}
finally {
	$env:FAB_TAG = $savedFabTag
}
