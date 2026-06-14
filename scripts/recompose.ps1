$ErrorActionPreference = 'Stop'

./decompose.ps1
./oshp.ps1

# hash.sh must use LF line endings; CRLF (common on Windows) breaks bash ($'\r': command not found).
$hashSh = Join-Path $PSScriptRoot 'hash.sh'
$hashText = [IO.File]::ReadAllText($hashSh)
$hashText = $hashText -replace "`r`n", "`n" -replace "`r", "`n"
$utf8NoBom = New-Object System.Text.UTF8Encoding $false
[IO.File]::WriteAllText($hashSh, $hashText, $utf8NoBom)
$output = bash ./hash.sh 2>&1
# print all script output
$output | ForEach-Object { Write-Host $_ }
# extract BUILD_HASH
$hashLine = $output | Select-String '^BUILD_HASH='
$env:BUILD_HASH = ($hashLine -split '=', 2)[1]

if ([string]::IsNullOrWhiteSpace($env:NUGET_HOME) -or -not (Test-Path -Path $env:NUGET_HOME -PathType Container)) {
    Write-Error "NUGET_HOME is not set or does not point to an existing directory."
    exit 1
}

Remove-Item -Path ".nuget" -Recurse -Force  -ErrorAction SilentlyContinue

mkdir .nuget

Copy-Item $env:NUGET_HOME/* .nuget/

docker compose -f ../docker-compose.yml down -v

$initSh = Join-Path $PSScriptRoot '../db/pg/init.sh'
$text = [IO.File]::ReadAllText($initSh)
$text = $text -replace "`r`n", "`n"
[IO.File]::WriteAllText($initSh, $text)

docker compose build --progress=plain --no-cache --pull --build-arg BUILD_INSTANT=$(Get-Date -Format "yyyy-MM-dd HH:mm:ss") --build-arg BUILD_HASH=$env:BUILD_HASH -f ../docker-compose.yml
#docker compose build --progress=plain --build-arg BUILD_INSTANT=$(Get-Date -Format "yyyy-MM-dd HH:mm:ss") --build-arg BUILD_HASH=$env:BUILD_HASH

docker compose -f ../docker-compose.yml up -d
docker exec fb__os_engine /usr/share/opensearch/plugins/opensearch-security/tools/securityadmin.sh `
  -cd "/usr/share/opensearch/config/opensearch-security/" `
  -cacert /usr/share/opensearch/config/root-ca.pem `
  -cert /usr/share/opensearch/config/admin.pem `
  -key /usr/share/opensearch/config/admin-key.pem `
  -nhnv `
  -icl
Write-Output "Finish setting up security in OPENSEARCH"
#docker logs -f fb__api
