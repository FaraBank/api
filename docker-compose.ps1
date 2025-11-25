$ErrorActionPreference = 'Stop'

Remove-Item -Path ".nuget" -Recurse -Force

mkdir .nuget

Copy-Item $env:NUGET_HOME/* .nuget/

docker compose -f .\docker-compose.yml down -v
if ($LASTEXITCODE -ne 0) { throw "Docker Down failed!" }

$text = [IO.File]::ReadAllText("./db/pg/init.sh")
$text = $text -replace "`r`n", "`n"
[IO.File]::WriteAllText("./db/pg/init.sh", $text)

docker compose -f .\docker-compose.yml build --no-cache --progress=plain 
if ($LASTEXITCODE -ne 0) { throw "Docker Down failed!" }

docker compose -f .\docker-compose.yml up -d
if ($LASTEXITCODE -ne 0) { throw "Docker Down failed!" }

Write-Host "Success!"