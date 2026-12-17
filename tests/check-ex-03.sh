#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
dotnet test "$root/tests/03/Ex03.Tests.csproj" --nologo --verbosity minimal
