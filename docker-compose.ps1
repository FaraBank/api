Remove-Item -Path ".nuget" -Recurse -Force
mkdir .nuget
copy $env:NUGET_HOME/* .nuget/
docker compose -f .\docker-compose.yml down -v
docker compose -f .\docker-compose.yml build --no-cache --progress=plain 
docker compose -f .\docker-compose.yml up -d 
