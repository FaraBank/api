$ErrorActionPreference = 'Stop'

bash ./app/hash.sh ./app/cs ./app/appsettings.json ./app/appsettings.Development.json ./app/Farabank.csproj

Remove-Item -Path ".nuget" -Recurse -Force

mkdir .nuget

Copy-Item $env:NUGET_HOME/* .nuget/

docker compose -f .\docker-compose.yml down -v

$text = [IO.File]::ReadAllText("./db/pg/init.sh")
$text = $text -replace "`r`n", "`n"
[IO.File]::WriteAllText("./db/pg/init.sh", $text)

#docker builder prune -af
#docker compose --progress plain -f .\docker-compose.yml build --no-cache --pull
docker compose build --progress=plain --no-cache --pull --build-arg BUILD_TIMESTAMP=$(Get-Date -Format "yyyy-MM-dd HH:mm:ss") 

docker compose -f .\docker-compose.yml up -d