# StudentCodeFirst

A basic Entity Framework **Code-First** console application.

Code-First means you write the C# classes first (`Student`, `Grade`) and Entity Framework
creates the database and tables from them, instead of designing the database first.

- `Models/Student.cs` and `Models/Grade.cs`: the entity classes
- `SchoolContext.cs`: the DbContext, with a DbSet for each class and the connection string
- `Program.cs`: creates the `SchoolDB` database and adds one student ("Bill")

## Run

```
dotnet run
```

Uses SQL Server LocalDB, which is installed with Visual Studio.
