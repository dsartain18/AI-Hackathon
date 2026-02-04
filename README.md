# AI.RulesEngine

A .NET 8 multi-project solution following clean architecture principles for building scalable and maintainable APIs with Azure deployment support.

## Overview

AI.RulesEngine is a comprehensive template solution that implements a layered architecture with separation of concerns, dependency injection, and modern development practices. The solution is designed for enterprise-grade applications with built-in support for Azure deployment, authentication, logging, and testing.

## Solution Structure

### API Projects
- **AI.RulesEngine.API** - ASP.NET Core Web API with Swagger/OpenAPI documentation
    - Controllers
    - DTO
- **AI.RulesEngine.Data** - Entity Framework Core data access layer with migrations support
- **AI.RulesEngine.DependencyResolution** - Autofac dependency injection and service configuration
    - DependencyRegister.cs -- AutoFac
        - Register Implementation (Concrete) classes to Interfaces for Manager and Repository layers
    - Automapper Profiles
        - Map DTOs to Entities and reverse map
        - Map Entities to database object and reverse map
    - Startup.cs
- **AI.RulesEngine.Managers** - Business logic and service orchestration layer
    - Interfaces
    - Implementation

### Shared Projects
- **AI.RulesEngine.Entities** - Objects used to pass data from Controller -> Manager -> Repository
    - Entities
    - Enums
- **AI.RulesEngine.Repositories** - Repository pattern implementations (for this endeavor communication to any outside source will go here vs having a separate Services project)
    - Interfaces
    - Implementation

### Test Projects
- **AI.RulesEngine.UnitTests.Api** - API layer unit tests
- **AI.RulesEngine.UnitTests.Repositories** - Repository layer unit tests
- **AI.RulesEngine.UnitTests.Managers** - Business logic layer unit tests

### Deployment
- **AzureResourceGroup** - Azure ARM templates and PowerShell deployment scripts
  - Infrastructure as Code for Azure resources
  - Environment-specific configurations (dev, qa, ua, prod)

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [SQL Server](https://www.microsoft.com/sql-server) (for local development)
- [Azure CLI](https://docs.microsoft.com/cli/azure/install-azure-cli) (for Azure deployment)
- [PowerShell 7+](https://github.com/PowerShell/PowerShell) (for deployment scripts)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd AI-Hackathon
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Configure Database Connection

Update the connection string in `AI.RulesEngine.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AIRulesEngine;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

### 4. Configure Azure AD (Optional)

If using Azure AD authentication, update the AzureAd section in `appsettings.json`:

```json
{
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
    "Audience": "your-audience"
  }
}
```

### 5. Run Database Migrations

```bash
cd AI.RulesEngine.API
dotnet ef database update --project ../AI.RulesEngine.Data
```

### 6. Run the Application

```bash
dotnet run --project AI.RulesEngine.API
```

The API will be available at:
- HTTPS: https://localhost:7001
- HTTP: http://localhost:5001
- Swagger UI: https://localhost:7001/swagger

## Building the Solution

```bash
# Build all projects
dotnet build

# Build in Release mode
dotnet build --configuration Release
```

## Running Tests

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity detailed

# Run tests with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Project Dependencies

### Key NuGet Packages

- **Autofac** (8.1.0) - IoC container for dependency injection
- **AutoMapper** (13.0.1) - Object-to-object mapping
- **Entity Framework Core** (8.0.0) - ORM for database access
- **Microsoft.Identity.Web** (3.2.0) - Azure AD authentication
- **Swashbuckle.AspNetCore** (6.8.1) - Swagger/OpenAPI documentation
- **xUnit** (2.9.2) - Unit testing framework
- **Moq** (4.20.72) - Mocking framework for tests
- **Azure.Storage.Blobs** (12.21.0) - Azure Blob Storage client
- **NLog** (5.3.4) - Logging framework

### Project References

```
AI.RulesEngine.API
├── AI.RulesEngine.DependencyResolution
├── AI.RulesEngine.Domain
├── AI.RulesEngine.Entities
└── AI.RulesEngine.Managers

AI.RulesEngine.DependencyResolution
├── AI.RulesEngine.Data
├── AI.RulesEngine.Domain
├── AI.RulesEngine.Entities
├── AI.RulesEngine.Managers
└── AI.RulesEngine.Repositories

AI.RulesEngine.Managers
├── AI.RulesEngine.Entities
└── AI.RulesEngine.Repositories

AI.RulesEngine.Repositories
├── AI.RulesEngine.Data
├── AI.RulesEngine.Domain
└── AI.RulesEngine.Entities

AI.RulesEngine.Data
└── AI.RulesEngine.Domain
```

## Azure Deployment

### Prerequisites

1. Install Azure PowerShell module:
```powershell
Install-Module -Name Az -AllowClobber -Scope CurrentUser
```

2. Login to Azure:
```powershell
Connect-AzAccount
Set-AzContext -SubscriptionId "your-subscription-id"
```

### Deploy Infrastructure

Navigate to the AzureResourceGroup directory and run:

```powershell
# Deploy to Development
.\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "AI-RulesEngine-DEV" -TemplateParametersFile "azuredeploy.parameters.dev.json"

# Deploy to QA
.\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "AI-RulesEngine-QA" -TemplateParametersFile "azuredeploy.parameters.qa.json"

# Deploy to Production
.\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "AI-RulesEngine-PROD" -TemplateParametersFile "azuredeploy.parameters.prod.json"
```

### Validate Template

```powershell
.\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "AI-RulesEngine-DEV" -TemplateParametersFile "azuredeploy.parameters.dev.json" -ValidateOnly
```

### Azure Resources Deployed

The ARM template deploys the following resources:

- **App Service Plan** - Hosting infrastructure
- **App Service** - Web application hosting
- **SQL Server** - Azure SQL database server
- **SQL Database** - Application database
- **Application Insights** - Monitoring and telemetry
- **Key Vault** - Secure secrets management

## Architecture

### Clean Architecture Layers

1. **Presentation Layer** (API)
   - Controllers
   - API models
   - Middleware

2. **Business Logic Layer** (Managers)
   - Business rules
   - Service orchestration
   - Validation

3. **Data Access Layer** (Repositories)
   - Repository implementations
   - Data access logic
   - External service integration

4. **Domain Layer**
   - Domain models
   - DTOs
   - Interfaces

5. **Infrastructure Layer** (DependencyResolution)
   - Dependency injection
   - Configuration
   - Cross-cutting concerns

### Design Patterns

- **Repository Pattern** - Abstraction over data access
- **Dependency Injection** - Loose coupling via Autofac
- **Unit of Work** - Transaction management
- **AutoMapper** - Object mapping
- **Adapter Pattern** - Logger abstraction

## Development Guidelines

### Adding New Features

1. Define entities in `AI.RulesEngine.Entities`
2. Create domain models/DTOs in `AI.RulesEngine.Domain`
3. Add database context and migrations in `AI.RulesEngine.Data`
4. Implement repositories in `AI.RulesEngine.Repositories`
5. Create business logic in `AI.RulesEngine.Managers`
6. Add controllers in `AI.RulesEngine.API/Controllers`
7. Register dependencies in `DependencyRegistrar.cs`
8. Write unit tests for each layer

### Code Standards

- Use meaningful variable and method names
- Follow C# coding conventions
- Document public APIs with XML comments
- Keep methods small and focused (Single Responsibility Principle)
- Use async/await for I/O operations
- Implement proper error handling
- Write unit tests for all business logic

### CORS Configuration

Update CORS settings in `appsettings.json`:

```json
{
  "CorsAllowedUrls": {
    "LocalBlazorURL": "https://localhost:7000",
    "DeployedBlazorURLs": "https://app1.example.com,https://app2.example.com"
  }
}
```

## Logging

The solution uses NLog for logging. Configure logging in `nlog.config` (create if needed):

```xml
<?xml version="1.0" encoding="utf-8" ?>
<nlog xmlns="http://www.nlog-project.org/schemas/NLog.xsd"
      xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <targets>
    <target name="logfile" xsi:type="File" fileName="logs/${shortdate}.log" />
    <target name="console" xsi:type="Console" />
  </targets>
  <rules>
    <logger name="*" minlevel="Info" writeTo="logfile,console" />
  </rules>
</nlog>
```

## Troubleshooting

### Common Issues

**Build Errors**
- Run `dotnet restore` to ensure all packages are restored
- Check that .NET 8 SDK is installed: `dotnet --version`

**Database Connection Issues**
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure TrustServerCertificate=True for local development

**Azure Deployment Fails**
- Verify Azure PowerShell module is installed
- Check Azure subscription permissions
- Validate ARM template: use `-ValidateOnly` flag

**Package Vulnerabilities**
- Review warnings and update packages as needed
- Microsoft.Identity.Web has known vulnerabilities - consider updating to latest version

## Contributing

1. Create a feature branch
2. Make your changes
3. Write/update tests
4. Ensure all tests pass
5. Submit a pull request

## License

[Specify your license here]

## Support

For issues and questions, please open an issue on the repository.

## Roadmap

- [ ] Add Entity Framework migrations
- [ ] Implement authentication middleware
- [ ] Add comprehensive API documentation
- [ ] Create integration tests
- [ ] Set up CI/CD pipelines
- [ ] Add health check endpoints
- [ ] Implement rate limiting
- [ ] Add API versioning
- [ ] Create developer documentation
- [ ] Add Docker support

## Additional Resources

- [.NET 8 Documentation](https://docs.microsoft.com/dotnet/core/whats-new/dotnet-8)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Autofac Documentation](https://autofac.readthedocs.io/)
- [Azure App Service](https://docs.microsoft.com/azure/app-service/)
- [Swagger/OpenAPI](https://swagger.io/specification/)
