$fabTag = & (Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) "scripts") "tag.ps1") -Repo $PSScriptRoot
$savedPaxTag = $env:FAB_TAG
$env:FAB_TAG = $fabTag

$env:FAB_TAG

try {
	docker compose -f compose.yml down -v
	docker volume rm fab__api__pg__vl
	docker volume rm fab__api__sw__vl
	docker volume rm fab__api__ltse__keys__vl
	docker volume rm fab__api__ltse__libs__vl
}
finally {
	$env:FAB_TAG = $savedPaxTag
}
