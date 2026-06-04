# Files to include
$files = @(
    ".dockerignore",
    ".editorconfig",
    ".gitattributes",
    ".gitignore",
    ".version.ps1"
)

$hashAlg = [System.Security.Cryptography.MD5]::Create()

$files |
    Sort-Object { [System.IO.Path]::GetFileName($_) } |
    ForEach-Object {
        $path = Resolve-Path $_

        $stream = [System.IO.File]::OpenRead($path)
        try {
            $buffer = New-Object byte[] 8192
            while (($read = $stream.Read($buffer, 0, $buffer.Length)) -gt 0) {
                $hashAlg.TransformBlock($buffer, 0, $read, $null, $null) | Out-Null
            }
        }
        finally {
            $stream.Dispose()
        }
    }

$hashAlg.TransformFinalBlock(@(), 0, 0) | Out-Null
$hash = [Convert]::ToHexString($hashAlg.Hash)
$hash = (($hash -split '(.{2})' | Where-Object { $_ }) -join '_')

$line = "{0}:{1}" -f (Get-Date -Format "yyMMdd.HHmm"), $hash

Add-Content -Path ".version" -Value $line

Write-Host $line