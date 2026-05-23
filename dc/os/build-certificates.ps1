New-Item -ItemType Directory -Path ".tls" -Force | Out-Null

# Root CA
openssl genrsa -out .tls/root-ca-key.pem 2048

openssl req -new -x509 -sha256 `
  -key .tls/root-ca-key.pem `
  -subj "/C=IR/ST=KHORASAN/L=MASHHAD/O=No1/OU=FB/CN==root.dns.a-record" `
  -out .tls/root-ca.pem `
  -days 10000 `
  -addext "basicConstraints = critical, CA:TRUE, pathlen:0" `
  -addext "keyUsage = critical, keyCertSign, cRLSign" `
  -addext "authorityKeyIdentifier = keyid"

# Admin cert
openssl genrsa -out .tls/admin-key-temp.pem 2048

openssl pkcs8 `
  -inform PEM `
  -outform PEM `
  -in .tls/admin-key-temp.pem `
  -topk8 `
  -nocrypt `
  -v1 PBE-SHA1-3DES `
  -out .tls/admin-key.pem

openssl req `
  -new `
  -key .tls/admin-key.pem `
  -subj "/C=IR/ST=KHORASAN/L=MASHHAD/O=No1/OU=FB/CN=A" `
  -out .tls/admin.csr

openssl x509 `
  -req `
  -in .tls/admin.csr `
  -CA .tls/root-ca.pem `
  -CAkey .tls/root-ca-key.pem `
  -CAcreateserial `
  -sha256 `
  -out .tls/admin.pem `
  -days 10000

# Client cert
openssl genrsa -out .tls/client-key-temp.pem 2048

openssl pkcs8 `
  -inform PEM `
  -outform PEM `
  -in .tls/client-key-temp.pem `
  -topk8 `
  -nocrypt `
  -v1 PBE-SHA1-3DES `
  -out .tls/client-key.pem

openssl req `
  -new `
  -key .tls/client-key.pem `
  -subj "/C=IR/ST=KHORASAN/L=MASHHAD/O=No1/OU=FB/CN==client.dns.a-record" `
  -out .tls/client.csr

"subjectAltName=DNS:client.dns.a-record" | Set-Content .tls/client.ext

openssl x509 `
  -req `
  -in .tls/client.csr `
  -CA .tls/root-ca.pem `
  -CAkey .tls/root-ca-key.pem `
  -CAcreateserial `
  -sha256 `
  -out .tls/client.pem `
  -days 10000 `
  -extfile .tls/client.ext

# Cleanup
Remove-Item .tls/admin-key-temp.pem -Force
Remove-Item .tls/admin.csr -Force
Remove-Item .tls/client-key-temp.pem -Force
Remove-Item .tls/client.csr -Force
Remove-Item .tls/client.ext -Force