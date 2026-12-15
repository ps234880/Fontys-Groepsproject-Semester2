# Sales-to-Dev Alignment Platform

Web application for Code for Good B.V. that lets Sales and Development work on the same deal before a contract is signed. Sales records a deal with goals, scope and use cases. Development rates the effort, links modules from the module library, accepts the deal or flags it as not feasible, and both sides discuss it in comments. The application keeps a change history, sends notifications and shows statistics.

Built by project group 3 (Fontys ICT, semester 2): Lars Hoofs, Thomas Wubben, Nikki Yi, Jiadi Yu, Tong Sheng Zhang and Enrique Hendriks.

## Requirements

- .NET 10 SDK
- MySQL 8 or MariaDB 10.6 or newer
- A current browser (tested in Chrome and Firefox)

## Run it

1. Create the database and load the scripts. The schema changed in the final version, so an existing database must be dropped and created again.

   ```
   mysql -u root -p -e "DROP DATABASE IF EXISTS sales2dev; CREATE DATABASE sales2dev;"
   mysql -u root -p sales2dev < sales2dev.sql
   mysql -u root -p sales2dev < sales2dev_seed.sql
   ```

2. Check the connection string `DefaultConnection` in `Dashboard_Sales-Dev/appsettings.json`. If your MySQL user has a password, do not commit it: use `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=sales2dev;Uid=root;Pwd=<password>;"` from the `Dashboard_Sales-Dev` folder, or the environment variable `ConnectionStrings__DefaultConnection`.

3. Start the application.

   ```
   dotnet run --project Dashboard_Sales-Dev
   ```

   Open http://localhost:5121.

## Test accounts

The seed script creates these accounts. They all use the password `sales2dev-demo`. Remove the seed data before real use.

| Email | Role |
| --- | --- |
| milan@example.com | Sales |
| lotte@example.com | Sales |
| sanne@example.com | Development |

## Tests

```
dotnet test
```

`Dashboard_Sales-Dev.Tests` contains xUnit tests for the business logic in the Logic project (validation, filtering, sorting, accepting a deal, whose turn it is, login). The repositories are replaced by test doubles, so no database is needed.

## Structure

| Project | Content |
| --- | --- |
| `Dashboard_Sales-Dev` | Web application: Razor Pages, forms, sign-in and roles |
| `Dashboard_Sales-Dev.Logic` | Business logic: models, services, validation, repository interfaces, password hashing |
| `Dashboard_Sales-Dev.DAL` | Data access: repositories that read and write the database with SQL |
| `Dashboard_Sales-Dev.Tests` | xUnit tests for the Logic project |

The pages call the services in the Logic project, and the services use the repository interfaces that the DAL implements. Business rules belong in the services, not in the pages or the repositories.

## Known limitations

- HTTPS is configured in the code (redirect and HSTS) but needs a server with a certificate. It was not tested.
- Safari was not tested.
- There is no screen to manage employees or change a password.
- The seed script contains test accounts and example deals.

More detail is in the Handover manual (v1.4), the Design document (v1.3) and the Testdocument (v0.4).
