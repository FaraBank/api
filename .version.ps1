$files = @(
    ".dockerignore",
    ".editorconfig",
    ".gitattributes",
    ".gitignore",
    ".version.ps1",
    ".version.sh"
)

$timestamp = Get-Date -Format "yyMMdd.HHmm"

$hashAlg = [System.Security.Cryptography.MD5]::Create()
$enc = [System.Text.Encoding]::UTF8

$dump = @()

$files |
    Sort-Object |
    ForEach-Object {

        $content = Get-Content $_ -Raw
        $content = $content -replace "`r`n", "`n"

        # remove comment lines
        $clean = ($content -split "`n" |
            Where-Object { $_ -notmatch '^\s*#' }
        ) -join "`n"

        # collect canonical input (THIS is what is hashed)
        $dump += $clean

        $bytes = $enc.GetBytes($clean)
        $hashAlg.TransformBlock($bytes, 0, $bytes.Length, $null, 0) | Out-Null
    }

$hashAlg.TransformFinalBlock(@(), 0, 0) | Out-Null

$hash = [Convert]::ToHexString($hashAlg.Hash)

# format AA_BB_CC
$hash = ($hash -split '(?<=..)(?=..)') -join '_'

# write dump file (canonical PS input)
$dump -join "`n" | Set-Content "ps_hash_input.txt" -Encoding UTF8

# write version line
$line = "{0}:{1}" -f $timestamp, $hash
Add-Content ".version" $line

Write-Host $line