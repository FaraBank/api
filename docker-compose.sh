#!/bin/bash

rm -rf .nuget
mkdir .nuget
cp -r $NUGET_HOME/* .nuget/
chmod +x ./db/pg/init.sh
sed -i '' 's/\r$//' ./db/pg/init.sh
docker compose -f ./docker-compose.yml down -v
docker compose --progress plain -f ./docker-compose.yml build --no-cache
docker compose -f ./docker-compose.yml up -d 
