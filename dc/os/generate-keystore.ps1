# Convert admin certificate
Get-Content .tls/root-ca.pem, .tls/admin.pem, .tls/admin-key.pem | Set-Content .tls/combined-admin.pem

Write-Host "Enter password for admin-cert.p12"
openssl pkcs12 `
    -export `
    -in .tls/combined-admin.pem `
    -out .tls/admin-cert.p12 `
    -name admin

Write-Host "Enter password for keystore.jks"
keytool -importkeystore `
    -srckeystore .tls/admin-cert.p12 `
    -srcstoretype pkcs12 `
    -destkeystore .tls/keystore.jks

# Import certificates to truststore
keytool -importcert `
    -keystore .tls/truststore.jks `
    -file .tls/root-ca.cer `
    -storepass changeit `
    -trustcacerts `
    -deststoretype pkcs12

# Cleanup
Remove-Item .tls/combined-admin.pem -ErrorAction SilentlyContinue
Remove-Item .tls/combined-node1.pem -ErrorAction SilentlyContinue