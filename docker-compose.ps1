$ErrorActionPreference = 'Stop'

Remove-Item -Path ".nuget" -Recurse -Force

mkdir .nuget

Copy-Item $env:NUGET_HOME/* .nuget/

docker compose -f .\docker-compose.yml down -v

$text = [IO.File]::ReadAllText("./db/pg/init.sh")
$text = $text -replace "`r`n", "`n"
[IO.File]::WriteAllText("./db/pg/init.sh", $text)

docker compose --progress plain -f .\docker-compose.yml build --no-cache --pull

docker compose -f .\docker-compose.yml up -d

Write-Host "Success!"