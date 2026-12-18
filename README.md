# Setup

## Database
We are using a centralized database for simplified development. Ask Andrew for connection details and to be added to IP allow-list.

We now use the Secret Manager for the connection details.
Everyone needs to run `dotnet user-secrets set "DefaultPassword" "{replace with password from Andrew}"` on their machine from the project directory (which is the default location when you open terminal).

Source: [Microsoft Documentation](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0&tabs=windows%2Cpowershell#set-a-secret)

### Scaffolding the API database

The API uses Pomelo with EF Core 9. For scaffolding, store a complete connection string locally in User Secrets; do not put the password in `appsettings.json` or generated source files:

```sh
dotnet user-secrets set "ConnectionStrings:ScaffoldConnection" "<complete MySQL connection string>" --project ScrumMovieTheater.API
```

Restore the local EF tool and scaffold into a separate directory without overwriting existing files:

```sh
dotnet tool restore
dotnet ef dbcontext scaffold "Name=ConnectionStrings:ScaffoldConnection" Pomelo.EntityFrameworkCore.MySql --project ScrumMovieTheater.API --startup-project ScrumMovieTheater.API --context ScaffoldedDbContext --output-dir Data/Scaffolded --no-onconfiguring
```

## UseFakeDevLogin
Setting in appsettings.json for the fake developer login.
Set this value to false if you want the website to run security for authentcation by its default way of everyone having to log in.
Set this value to true if you want the developer view where you can see how the code would work for all users.