## Stock Market API

This is a RESTful API built with ASP.NET Core and Entity Framework Core. 
I built this project alongside a tutorial to gain a foundational understanding of C# backend development before starting to develop my own projects.

## Tech Stack
* **Framework:** ASP.NET Core Web API (.NET 10)
* **Database:** SQLite Server & Entity Framework Core
* **Authentication:** ASP.NET Core Identity & JWT Tokens

## What I Learned
* Configure **One-to-Many** and **Many-to-Many** database relationships using EF Core.
* Use **DTOs** and Mappers to prevent infinite loops and protect data.
* Implement **Repository Pattern** and Dependency Injection to keep controllers clean.
* Secure endpoints using **JWT authentication**.

## Acknowledgments
The foundational architecture of this project was built by following the **ASP.NET Web API .NET 8 Tutorial 2024** by **Teddy Smith**(https://www.youtube.com/playlist?list=PL82C6-O4XrHfrGOCPmKmwTO7M0avXyQKc). Since it used an older version of .NET i came across a few problems, which i successfully fixed. Then improved a couple of DTOs, removed some of redudant code and moved a few methods to a different file to keep repositories a little more clean.
