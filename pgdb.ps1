$fabTag = & (Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) "scripts") "tag.ps1") -Repo $PSScriptRoot
$savedFabTag = $env:FAB_TAG
$env:FAB_TAG = $fabTag

$env:FAB_TAG

try {
	docker compose rm -sfv pgdb
	docker compose up -d
}
finally {
	$env:FAB_TAG = $savedFabTag
}
