$ErrorActionPreference = 'Stop'

bash ./app/hash.sh ./app --exclude bin obj 

Remove-Item -Path ".nuget" -Recurse -Force

mkdir .nuget

Copy-Item $env:NUGET_HOME/* .nuget/

docker compose -f .\docker-compose.yml down -v

$initSh = Join-Path $PSScriptRoot 'db/pg/init.sh'
$text = [IO.File]::ReadAllText($initSh)
$text = $text -replace "`r`n", "`n"
[IO.File]::WriteAllText($initSh, $text)

#docker builder prune -af
#docker compose --progress plain -f .\docker-compose.yml build --no-cache --pull
docker compose build --progress=plain --no-cache --pull --build-arg BUILD_TIMESTAMP=$(Get-Date -Format "yyyy-MM-dd HH:mm:ss") 

docker compose -f .\docker-compose.yml up -d