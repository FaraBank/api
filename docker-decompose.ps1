docker rm -f fbpgdb
docker rm -f fbpgmg
docker rm -f fbapi
docker rm -f fbfwy
docker rm -f fbkc
docker ps -a --filter volume=fbpgvl -q | ForEach-Object { docker rm -f $_ }
docker volume rm fbpgvl

$net="fbnet"
docker network inspect $net --format '{{range $id, $c := .Containers}}{{println $id}}{{end}}' |
ForEach-Object { docker rm -f $_ }
docker network rm $net