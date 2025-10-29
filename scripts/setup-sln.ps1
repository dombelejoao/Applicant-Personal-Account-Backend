
param()
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
Set-Location $root

if (-not (Test-Path "AdmissionsSuite.sln")) {
  dotnet new sln -n AdmissionsSuite
}

function AddProj($p) { dotnet sln add $p }

AddProj "src/Shared/Shared.Domain/Shared.Domain.csproj"
AddProj "src/Shared/Shared.Contracts/Shared.Contracts.csproj"
AddProj "src/Shared/Shared.Infrastructure/Shared.Infrastructure.csproj"
AddProj "src/Identity.Api/Identity.Api.csproj"
AddProj "src/Catalog.Api/Catalog.Api.csproj"
AddProj "src/Admissions.Api/Admissions.Api.csproj"
if (Test-Path "src/Notifications.Worker/Notifications.Worker.csproj") { AddProj "src/Notifications.Worker/Notifications.Worker.csproj" }

if (Test-Path "tests/Identity.Tests/Identity.Tests.csproj") { AddProj "tests/Identity.Tests/Identity.Tests.csproj" }
if (Test-Path "tests/Admissions.Tests/Admissions.Tests.csproj") { AddProj "tests/Admissions.Tests/Admissions.Tests.csproj" }
if (Test-Path "tests/Catalog.Tests/Catalog.Tests.csproj") { AddProj "tests/Catalog.Tests/Catalog.Tests.csproj" }

Write-Host "Solution wired. Run 'dotnet restore'."


# â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
# Docker
# â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

