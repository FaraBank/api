$scripts = Join-Path (Split-Path -Parent $PSScriptRoot) "scripts"
$savedEnv = [Environment]::GetEnvironmentVariables()

try {
    $envNames = @( & (Join-Path $scripts "env.ps1") -Repo $PSScriptRoot )
    $fabTag = & (Join-Path $scripts "tag.ps1") -Repo $PSScriptRoot

    echo $fabTag

    $buildArgs = @()
    foreach ($name in $envNames) {
        if ([string]::IsNullOrWhiteSpace($name)) {
            continue
        }

        $buildArgs += "--build-arg"
        $buildArgs += $name
    }

    $buildArgs += "--build-arg"
    $buildArgs += "BUILD_MODE=local"

    # Packages in this folder are used besides nuget.org.
    $homeDirectory = if ($env:HOME) { $env:HOME } else { $env:USERPROFILE }
    $nugetLocal = if (-not [string]::IsNullOrWhiteSpace($env:NUGET_HOME)) { $env:NUGET_HOME } else { Join-Path $homeDirectory ".n2x" }
    if (-not (Test-Path -LiteralPath $nugetLocal -PathType Container)) {
        New-Item -ItemType Directory -Force -Path $nugetLocal | Out-Null
    }

    docker build --load @buildArgs --build-context "n2x=$nugetLocal" -t "ghcr.io/farabank/api-local:$fabTag" -f ./app/Dockerfile ./
}
finally {
    & (Join-Path $scripts "env.restore.ps1") -Saved $savedEnv
}
