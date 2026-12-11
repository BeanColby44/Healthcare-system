param(
    [string]$BaseUrl = 'http://localhost:5080'
)

$ErrorActionPreference = 'Stop'
$base = $BaseUrl.TrimEnd('/')

$root = Invoke-WebRequest "$base/" -TimeoutSec 10
$metadata = $root.Content | ConvertFrom-Json
if ($root.StatusCode -ne 200 -or
    $metadata.name -ne 'Healthcare System API' -or
    $metadata.version -ne '0.1.0' -or
    $metadata.health -ne '/health') {
    throw 'API metadata response did not match the expected contract.'
}

$health = Invoke-WebRequest "$base/health" -TimeoutSec 10
if ($health.StatusCode -ne 200 -or $health.Content.Trim() -ne 'Healthy') {
    throw 'Liveness endpoint did not return HTTP 200 Healthy.'
}

$missing = Invoke-WebRequest "$base/route-that-does-not-exist" -SkipHttpErrorCheck -TimeoutSec 10
if ($missing.StatusCode -ne 404) {
    throw 'An unknown route should return HTTP 404.'
}

Write-Output 'PASS: API metadata, liveness, and unknown-route checks.'
