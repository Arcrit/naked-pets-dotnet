# Naked Pets

## Quality gates

Run these commands from the repository root with the .NET 11 SDK:

```powershell
dotnet test .\tests\NakedPets.Tests\NakedPets.Tests.csproj
dotnet stryker
```

The test command fails if line coverage of `NakedPets.Domain` or
`NakedPets.Application` falls below 100%. The Stryker command uses
`stryker-config.json` and fails if the mutation score falls below 100%.
