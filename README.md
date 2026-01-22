# Mini-CRM

A mini CRM web application developed using *ASP.NET MVC 5* and *Entity Framework (Code First)*.

## Project Description
This project allows users to manage companies and track sales/meeting activities related to each company.  
Each company can have multiple meetings recorded with date, type and notes.

## Features
- Company management (Create, List, Edit, Delete)
- Meeting management linked to companies
- Company detail page with related meetings
- Simple Bootstrap-based UI

## Technologies Used
- ASP.NET MVC 5
- Entity Framework 6 (Code First)
- SQL Server (LocalDB)
- Bootstrap (CDN)

## How to Run the Project
1. Clone the repository
2. Open the .sln file in Visual Studio
3. Restore NuGet packages
4. Run Update-Database from Package Manager Console
5. Start the project with IIS Express (F5)

## Planned Improvements
- Add edit/delete functionality for meetings

- ## Missing / Future Improvements

The following features were considered but not implemented due to time and scope limitations:

- User authentication and authorization (login, roles)
- Input validation and error handling improvements
- Pagination and search functionality for company and meeting lists
- More detailed reporting and dashboard views
- UI/UX improvements with more advanced Bootstrap components
- Deployment configuration for a production environment

These improvements can be implemented to make the application more scalable and production-ready.
- Improve UI with more Bootstrap components
- Add validation and error handling
