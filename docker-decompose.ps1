docker rm -f seq_hash_pass
docker rm -f fbseq
docker rm -f fbseqcli
docker rm -f fbsqlcli
docker rm -f fbpgdb
docker rm -f fbpgmg
docker rm -f fbapi
docker rm -f fbfwy
docker rm -f fbkc
docker ps -a --filter volume=fbpgvl -q | ForEach-Object { docker rm -f $_ }
docker volume rm fbpgvl
docker volume rm fbsqvl

$net="fbnet"
docker network inspect $net --format '{{range $id, $c := .Containers}}{{println $id}}{{end}}' |
ForEach-Object { docker rm -f $_ }
docker network rm $net

docker ps -a