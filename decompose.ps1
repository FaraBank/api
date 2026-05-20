docker rm -f fb__os_engine
docker rm -f fb__os_dashboards
docker rm -f fb__pgdb
docker rm -f fb__pgmg
docker rm -f fb__api
docker rm -f fb__fwy
docker rm -f fb__kc
docker ps -a --filter volume=fb__pgvl -q | ForEach-Object { docker rm -f $_ }
docker volume rm fb__pgvl

docker ps -a --filter volume=fb__osvl -q | ForEach-Object { docker rm -f $_ }
docker volume rm fb__osvl

$net="fb__net"
docker network inspect $net --format '{{range $id, $c := .Containers}}{{println $id}}{{end}}' |
ForEach-Object { docker rm -f $_ }
docker network rm $net

docker ps -a --format "{{.Names}}"