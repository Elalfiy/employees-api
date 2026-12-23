# Case study: Employees Management API

Level: Intermediate

## Scenario

A company keeps its employees in Excel files. HR needs one place to add, edit and search the employees and see the numbers of every department.

## Rules

- Only the logged in HR user can use the API (JWT)
- Employee email is unique, salary more than 0, hire date not in the future
- A department with employees can't be deleted
- Search by name or job, filter by department or active, 10 in every page
- Statistics: total, active, average salary and salaries of every department

## Tables

AppUser, Department, Employee

## Tested

25 requests were sent to the running API: right data, wrong data, another customer's account and requests without a token.
