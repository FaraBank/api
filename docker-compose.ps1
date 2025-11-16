Remove-Item -Path ".nuget" -Recurse -Force
mkdir .nuget
copy $env:NUGET_HOME/* .nuget/
docker compose -f .\docker-compose.yml down -v
docker compose build --no-cache -f .\docker-compose.yml
docker compose -f .\docker-compose.yml up -d 
