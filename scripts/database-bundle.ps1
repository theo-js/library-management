dotnet ef migrations bundle `
    --project ./src/Library.Infrastructure/Library.Infrastructure.csproj `
    --startup-project ./src/Library.Http/Librarian.Api/Library.Http.Librarian.Api.csproj `
    --context AppDbContext `
    --output ./artifacts/efbundle.exe `
    --force