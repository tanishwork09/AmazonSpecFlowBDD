param
(
    # Optional test filter.
    # Examples:
    # TestCategory=UI
    # TestCategory=AmazonHttp
    [string]$Filter = ""
)

$ErrorActionPreference = "Stop"

# ---------------------------------------------------------
# PATHS
# ---------------------------------------------------------

# Folder containing this PowerShell script.
$solutionFolder = $PSScriptRoot

# Project folder.
$projectFolder = Join-Path `
    $solutionFolder `
    "AmazonSpecFlowBDD"

# Project file.
$projectFile = Join-Path `
    $projectFolder `
    "AmazonSpecFlowBDD.csproj"

# Build output folder.
$outputFolder = Join-Path `
    $projectFolder `
    "bin\Debug\net10.0"

# Compiled test DLL.
$testAssembly = Join-Path `
    $outputFolder `
    "AmazonSpecFlowBDD.dll"

# LivingDoc test-execution file.
$testExecutionJson = Join-Path `
    $outputFolder `
    "TestExecution.json"

# Report destination.
$reportsFolder = Join-Path `
    $projectFolder `
    "Reports"

# Latest report file.
$latestReport = Join-Path `
    $reportsFolder `
    "LivingDoc_Latest.html"

# ---------------------------------------------------------
# VALIDATE PROJECT
# ---------------------------------------------------------

if (-not (Test-Path $projectFile))
{
    Write-Host "Project file not found:" -ForegroundColor Red
    Write-Host $projectFile
    exit 1
}

# ---------------------------------------------------------
# CREATE REPORTS FOLDER
# ---------------------------------------------------------

if (-not (Test-Path $reportsFolder))
{
    New-Item `
        -ItemType Directory `
        -Path $reportsFolder `
        -Force | Out-Null
}

# ---------------------------------------------------------
# CHECK LIVINGDOC
# ---------------------------------------------------------

if (-not (Get-Command livingdoc -ErrorAction SilentlyContinue))
{
    Write-Host "LivingDoc CLI is not installed." -ForegroundColor Red
    Write-Host "Install it using:"
    Write-Host `
        "dotnet tool install --global SpecFlow.Plus.LivingDoc.CLI --version 3.9.57" `
        -ForegroundColor Yellow

    exit 1
}

# ---------------------------------------------------------
# FLUSH OLD REPORT DATA
# ---------------------------------------------------------

Write-Host ""
Write-Host "Flushing old LivingDoc data..." -ForegroundColor Cyan

# Remove the previous execution JSON.
if (Test-Path $testExecutionJson)
{
    Remove-Item $testExecutionJson -Force
}

# Remove only the Latest report.
# Old timestamped reports remain saved.
if (Test-Path $latestReport)
{
    Remove-Item $latestReport -Force
}

# ---------------------------------------------------------
# RUN TESTS
# ---------------------------------------------------------

Write-Host ""
Write-Host "Running tests..." -ForegroundColor Cyan

if ([string]::IsNullOrWhiteSpace($Filter))
{
    dotnet test `
        $projectFile `
        --configuration Debug
}
else
{
    Write-Host "Test filter: $Filter" -ForegroundColor Yellow

    dotnet test `
        $projectFile `
        --configuration Debug `
        --filter $Filter
}

$testExitCode = $LASTEXITCODE

# ---------------------------------------------------------
# CHECK OUTPUT FILES
# ---------------------------------------------------------

if (-not (Test-Path $testAssembly))
{
    Write-Host ""
    Write-Host "Test DLL was not found:" -ForegroundColor Red
    Write-Host $testAssembly
    exit 1
}

# Search for TestExecution.json if it was generated elsewhere.
if (-not (Test-Path $testExecutionJson))
{
    $foundJson = Get-ChildItem `
        -Path $projectFolder `
        -Filter "TestExecution.json" `
        -Recurse `
        -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    if ($null -ne $foundJson)
    {
        $testExecutionJson = $foundJson.FullName
    }
    else
    {
        Write-Host ""
        Write-Host "TestExecution.json was not generated." `
            -ForegroundColor Red

        Write-Host "Check that this package is installed:"
        Write-Host "SpecFlow.Plus.LivingDocPlugin"

        exit 1
    }
}

# ---------------------------------------------------------
# CREATE TIMESTAMPED REPORT
# ---------------------------------------------------------

$timestamp = Get-Date -Format "yyyy-MM-dd_HH-mm-ss"

$reportName =
    "LivingDoc_Report_$timestamp.html"

$timestampedReport = Join-Path `
    $reportsFolder `
    $reportName

Write-Host ""
Write-Host "Generating LivingDoc report..." `
    -ForegroundColor Cyan

livingdoc test-assembly `
    $testAssembly `
    -t $testExecutionJson `
    --output $timestampedReport

$livingDocExitCode = $LASTEXITCODE

if ($livingDocExitCode -ne 0)
{
    Write-Host ""
    Write-Host "LivingDoc report generation failed." `
        -ForegroundColor Red

    exit $livingDocExitCode
}

# ---------------------------------------------------------
# CREATE LATEST COPY
# ---------------------------------------------------------

Copy-Item `
    $timestampedReport `
    $latestReport `
    -Force

Write-Host ""
Write-Host "Report generated successfully." `
    -ForegroundColor Green

Write-Host ""
Write-Host "Timestamped report:"
Write-Host $timestampedReport `
    -ForegroundColor Yellow

Write-Host ""
Write-Host "Latest report:"
Write-Host $latestReport `
    -ForegroundColor Yellow

# Open the latest report automatically.
Start-Process $latestReport

# Keep the original test result.
exit $testExitCode