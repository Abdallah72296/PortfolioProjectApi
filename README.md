# Portfolio Project API

A production-oriented **ASP.NET Core Web API** for a personal portfolio system, built with a layered architecture and modern .NET technologies.

The project is designed to separate API, business logic, data access, and infrastructure concerns, making the codebase easier to maintain and extend.

## 🎯 Project Overview

The API provides the backend foundation for managing portfolio-related data and exposes application functionality through HTTP APIs.

It is built with **.NET 9** and uses **SQL Server**, **Entity Framework Core**, and authentication components based on **JWT Bearer**.

## 🧱 Architecture

The solution is split into focused projects:

```text
PortfolioprojectApi.sln
│
├── PortfolioprojectApi
│   └── API / HTTP layer
│
├── PortfolioprojectApi.Core
│   └── Core application/domain components
│
├── PortfolioprojectApi.Services
│   └── Business/application services
│
├── PortfolioprojectApi.Data
│   └── Data-access components
│
└── portfolioProjectApi.Infrastructure
    └── Infrastructure concerns
```

This separation follows the **Separation of Concerns** principle and keeps responsibilities isolated across the solution.

## 🛠️ Technologies

- **C#**
- **.NET 9**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server**
- **JWT Bearer Authentication**
- **Microsoft Identity Web**
- **OpenAPI**
- **Scalar API Reference**

## 🔐 Authentication & API

The API project includes JWT Bearer authentication support and Microsoft Identity Web integration.

OpenAPI support is included for exploring and documenting the API, with **Scalar** configured as the API reference interface.

## ✨ Engineering Practices

- Layered architecture
- Separation of concerns
- Dependency Injection
- Entity Framework Core
- RESTful API development
- JWT-based authentication support
- OpenAPI documentation
- Dedicated Services, Data, Core, and Infrastructure layers

## 🚀 Getting Started

### Prerequisites

- **.NET 9 SDK**
- **SQL Server**
- Visual Studio 2022 or another compatible .NET IDE

### Run locally

1. Clone the repository.

```bash
git clone https://github.com/Abdallah72296/PortfolioprojectApi.git
cd PortfolioprojectApi
```

2. Restore dependencies:

```bash
dotnet restore
```

3. Configure the required database and authentication settings in the application's configuration.

4. Apply Entity Framework Core migrations if required by the current database setup.

5. Build the solution:

```bash
dotnet build
```

6. Run the API:

```bash
dotnet run --project PortfolioprojectApi/PortfolioprojectApi.csproj
```

7. Open the configured OpenAPI/Scalar endpoint to explore the available API operations.

> **Note:** Do not commit production secrets, connection strings, or authentication credentials to source control.

## 📌 Why This Project Matters

This project demonstrates practical backend engineering with modern **ASP.NET Core**, including:

- Structuring a multi-project backend solution
- Separating business logic from infrastructure and data access
- Integrating SQL Server with Entity Framework Core
- Preparing an API for authenticated access
- Providing API documentation through OpenAPI/Scalar

## 👨‍💻 Author

**Abdallah Abdeltawab**

- GitHub: https://github.com/Abdallah72296
- LinkedIn: https://www.linkedin.com/in/abdallah-abdeltawab-54b58b226
