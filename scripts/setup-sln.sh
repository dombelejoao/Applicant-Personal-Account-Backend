
#!/usr/bin/env bash
set -euo pipefail

root_dir=$(cd "$(dirname "$0")/.." && pwd)
cd "$root_dir"

# Create solution
if [ ! -f "AdmissionsSuite.sln" ]; then
  dotnet new sln -n AdmissionsSuite
fi

# Add projects
add() { dotnet sln add "$1"; }

add src/Shared/Shared.Domain/Shared.Domain.csproj
add src/Shared/Shared.Contracts/Shared.Contracts.csproj
add src/Shared/Shared.Infrastructure/Shared.Infrastructure.csproj
add src/Identity.Api/Identity.Api.csproj
add src/Catalog.Api/Catalog.Api.csproj
add src/Admissions.Api/Admissions.Api.csproj
add src/Notifications.Worker/Notifications.Worker.csproj || true

# Test projects (optional)
[ -f tests/Identity.Tests/Identity.Tests.csproj ] && add tests/Identity.Tests/Identity.Tests.csproj || true
[ -f tests/Admissions.Tests/Admissions.Tests.csproj ] && add tests/Admissions.Tests/Admissions.Tests.csproj || true
[ -f tests/Catalog.Tests/Catalog.Tests.csproj ] && add tests/Catalog.Tests/Catalog.Tests.csproj || true

echo "Solution wired. Run 'dotnet restore' now."

