#!/bin/bash

rm -rf .nuget
mkdir .nuget
cp -r $NUGET_HOME/* .nuget/
docker compose -f ./docker-compose.yml down -v
docker compose -f ./docker-compose.yml build --no-cache --progress=plain 
docker compose -f ./docker-compose.yml up -d 
