# Employees Management API

A company keeps its employees in Excel files. HR needs one place to add, edit and search the employees and see the numbers of every department.

**Built with:** ASP.NET Core Web API, EF Core, SQL Server, JWT, Swagger

## How to run

1. Open `EmployeesApi.sln` and run it
2. On the first run it creates the database `EmployeesDb` on `(localdb)\MSSQLLocalDB` and adds the test data
3. Swagger opens on `http://localhost:5090/swagger`

You can also make the tables yourself with `database/create.sql`.

## Test account

| Name | Email | Password | Note |
|---|---|---|---|
| Youssef Elalfy | youssefelalfiy1@gmail.com | 123456 | HR user |

Call login, copy the token and press **Authorize** in Swagger.

## Endpoints

- POST /api/auth/login
- GET, POST, PUT, DELETE /api/departments
- GET, POST, PUT, DELETE /api/employees
- GET /api/employees/stats

The mobile app for this API is [employees-app-flutter](https://github.com/Elalfiy/employees-app-flutter).

The scenario and the rules are in [CASE_STUDY.md](CASE_STUDY.md).
