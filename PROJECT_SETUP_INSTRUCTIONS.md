# Project Setup Instructions: ai-api-template

This document provides step-by-step instructions to create a .NET 8 multi-project solution similar to the UATApp solution structure. The solution follows a clean architecture pattern with API, Data, Domain, Entities, Managers, Repositories, and supporting projects.

## Prerequisites

- .NET 8 SDK installed
- Visual Studio 2022 or Visual Studio Code
- SQL Server (for Entity Framework migrations)

## Solution Structure Overview

The solution consists of the following projects organized into solution folders:

### API Projects Folder
- **ai-api-template.API** - Web API project
- **ai-api-template.Data** - Data access layer with Entity Framework Core
- **ai-api-template.DependencyResolution** - Dependency injection and configuration
- **ai-api-template.Managers** - Business logic layer

### Shared Projects Folder
- **ai-api-template.Domain** - Domain models and DTOs
- **ai-api-template.Entities** - Entity models
- **ai-api-template.Repositories** - Repository pattern implementations

### Test Projects Folder
- **ai-api-template.UnitTests.Api** - API unit tests
- **ai-api-template.UnitTests.Repositories** - Repository unit tests
- **ai-api-template.UnitTests.Managers** - Manager unit tests

### Deployment Projects
- **AzureResourceGroup** - Azure ARM templates and deployment scripts for infrastructure as code

### Additional Projects
- **ai-api-template.Blazor** - Blazor WebAssembly frontend (optional)

## Step 1: Create Solution and Directory Structure

```bash
# Create root solution directory
mkdir ai-api-template
cd ai-api-template

# Create solution file
dotnet new sln -n ai-api-template

# Create subdirectories
mkdir nuget
```

## Step 2: Create NuGet Configuration

Create `nuget/NuGet.config`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" protocolVersion="3" />
  </packageSources>
</configuration>
```

## Step 3: Create Azure Resource Group Deployment Project

Create the AzureResourceGroup directory for Azure ARM templates and deployment scripts:

```bash
mkdir AzureResourceGroup
cd AzureResourceGroup
```

### Create AzureResourceGroup.deployproj

Create `AzureResourceGroup/AzureResourceGroup.deployproj`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="4.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <ItemGroup Label="ProjectConfigurations">
    <ProjectConfiguration Include="Debug|AnyCPU">
      <Configuration>Debug</Configuration>
      <Platform>AnyCPU</Platform>
    </ProjectConfiguration>
    <ProjectConfiguration Include="Release|AnyCPU">
      <Configuration>Release</Configuration>
      <Platform>AnyCPU</Platform>
    </ProjectConfiguration>
  </ItemGroup>
  <PropertyGroup Label="Globals">
    <ProjectGuid>0b0cca5a-f586-40ab-b712-16542ecacb2c</ProjectGuid>
  </PropertyGroup>
  <PropertyGroup>
    <PrepareForBuildDependsOn>
    </PrepareForBuildDependsOn>
  </PropertyGroup>
  <Import Condition=" Exists('Deployment.targets') " Project="Deployment.targets" />
  <Import Project="$(MSBuildToolsPath)\Microsoft.Common.targets" />
  <!-- vertag<:>start tokens<:>maj.min -->
  <Import Condition=" Exists('$(MSBuildExtensionsPath)\Microsoft\VisualStudio\v$(VisualStudioVersion)\Deployment\1.1\DeploymentProject.targets') " Project="$(MSBuildExtensionsPath)\Microsoft\VisualStudio\v$(VisualStudioVersion)\Deployment\1.1\DeploymentProject.targets" />
  <!-- vertag<:>end -->
  <ItemGroup>
    <Content Include="azuredeploy.json">
      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
    </Content>
    <Content Include="azuredeploy.parameters.dev.json">
      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
    </Content>
    <Content Include="azuredeploy.parameters.prod.json">
      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
    </Content>
    <Content Include="azuredeploy.parameters.qa.json">
      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
    </Content>
    <Content Include="azuredeploy.parameters.ua.json">
      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
    </Content>
    <None Include="Deployment.targets">
      <Visible>False</Visible>
    </None>
    <Content Include="Deploy-AzureResourceGroup.ps1">
      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
    </Content>
  </ItemGroup>
  <Target Name="GetReferenceAssemblyPaths" />
</Project>
```

### Create Deployment.targets

Create `AzureResourceGroup/Deployment.targets`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="4.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <PropertyGroup>
    <Configuration Condition=" '$(Configuration)' == '' ">Debug</Configuration>
    <Platform Condition=" '$(Platform)' == '' ">AnyCPU</Platform>
    <OutputPath>bin\$(Configuration)\</OutputPath>
    <DebugSymbols>false</DebugSymbols>
    <SkipCopyBuildProduct>true</SkipCopyBuildProduct>
    <AddAdditionalExplicitAssemblyReferences>false</AddAdditionalExplicitAssemblyReferences>
    <TargetRuntime>None</TargetRuntime>
    <BaseIntermediateOutputPath Condition="'$(BaseIntermediateOutputPath)'=='' ">obj\</BaseIntermediateOutputPath>
    <BaseIntermediateOutputPath Condition=" !HasTrailingSlash('$(BaseIntermediateOutputPath)') ">$(BaseIntermediateOutputPath)\</BaseIntermediateOutputPath>
    <IntermediateOutputPath>$(BaseIntermediateOutputPath)$(Configuration)\</IntermediateOutputPath>
    <ProjectReferencesOutputPath Condition=" '$(ProjectReferencesOutputPath)' == '' ">$(IntermediateOutputPath)ProjectReferences</ProjectReferencesOutputPath>
    <ProjectReferencesOutputPath Condition=" !HasTrailingSlash('$(ProjectReferencesOutputPath)') ">$(ProjectReferencesOutputPath)\</ProjectReferencesOutputPath>
    <StageArtifacts Condition=" '$(StageArtifacts)' == '' ">true</StageArtifacts>
  </PropertyGroup>

  <PropertyGroup>
    <DefineCommonItemSchemas>false</DefineCommonItemSchemas>
    <DefineCommonCapabilities>false</DefineCommonCapabilities>
  </PropertyGroup>

  <ProjectExtensions>
    <ProjectCapabilities>
      <DeploymentProject />
    </ProjectCapabilities>
  </ProjectExtensions>

  <ItemDefinitionGroup>
    <Content>
      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
    </Content>
    <None>
      <CopyToOutputDirectory>Never</CopyToOutputDirectory>
    </None>
    <ProjectReference>
      <Private>false</Private>
      <Targets>Build</Targets>
    </ProjectReference>
  </ItemDefinitionGroup>

  <Target Name="CreateManifestResourceNames" />

  <PropertyGroup>
    <StageArtifactsDependsOn>
      _GetDeploymentProjectContent;
      _CalculateContentOutputRelativePaths;
      _GetReferencedProjectsOutput;
      _CalculateArtifactStagingDirectory;
      _CopyOutputToArtifactStagingDirectory;
    </StageArtifactsDependsOn>
  </PropertyGroup>

  <Target Name="_CopyOutputToArtifactStagingDirectory">
    <Copy SourceFiles="@(DeploymentProjectContentOutput)" DestinationFiles="$(ArtifactStagingDirectory)\$(MSBuildProjectName)%(RelativePath)" />
    <Copy SourceFiles="@(BuildProjectReferencesOutput)" DestinationFiles="$(ArtifactStagingDirectory)\$(MSBuildProjectName)\%(ProjectName)\%(RecursiveDir)%(FileName)%(Extension)" />
  </Target>

  <Target Name="_GetDeploymentProjectContent">
    <MSBuild Projects="$(MSBuildProjectFile)" Targets="ContentFilesProjectOutputGroup">
      <Output TaskParameter="TargetOutputs" ItemName="DeploymentProjectContentOutput" />
    </MSBuild>
  </Target>

  <Target Name="_GetReferencedProjectsOutput">
    <PropertyGroup>
      <MsBuildProperties>Configuration=$(Configuration);Platform=$(Platform)</MsBuildProperties>
    </PropertyGroup>

    <MSBuild Projects="@(ProjectReference)"
             BuildInParallel="$(BuildInParallel)"
             Properties="$(MsBuildProperties)"
             Targets="%(ProjectReference.Targets)" />

    <ItemGroup>
      <BuildProjectReferencesOutput Include="%(ProjectReference.IncludeFilePath)">
        <ProjectName>$([System.IO.Path]::GetFileNameWithoutExtension('%(ProjectReference.Identity)'))</ProjectName>
      </BuildProjectReferencesOutput>
    </ItemGroup>
  </Target>

  <Target Name="_CalculateArtifactStagingDirectory" Condition=" '$(ArtifactStagingDirectory)'=='' ">
    <PropertyGroup>
      <ArtifactStagingDirectory Condition=" '$(OutDir)'!='' ">$(OutDir)</ArtifactStagingDirectory>
      <ArtifactStagingDirectory Condition=" '$(ArtifactStagingDirectory)'=='' ">$(OutputPath)</ArtifactStagingDirectory>
      <ArtifactStagingDirectory Condition=" !HasTrailingSlash('$(ArtifactStagingDirectory)') ">$(ArtifactStagingDirectory)\</ArtifactStagingDirectory>
      <ArtifactStagingDirectory>$(ArtifactStagingDirectory)staging\</ArtifactStagingDirectory>
      <ArtifactStagingDirectory Condition=" '$(Build_StagingDirectory)'!='' AND '$(TF_Build)'=='True' ">$(Build_StagingDirectory)</ArtifactStagingDirectory>
    </PropertyGroup>
  </Target>

  <!-- Appends each of the deployment project's content output files with metadata indicating its relative path from the deployment project's folder. -->
  <Target Name="_CalculateContentOutputRelativePaths"
          Outputs="%(DeploymentProjectContentOutput.Identity)">
    <PropertyGroup>
      <_OriginalIdentity>%(DeploymentProjectContentOutput.Identity)</_OriginalIdentity>
      <_RelativePath>$(_OriginalIdentity.Replace('$(MSBuildProjectDirectory)', ''))</_RelativePath>
    </PropertyGroup>

    <ItemGroup>
      <DeploymentProjectContentOutput>
        <RelativePath>$(_RelativePath)</RelativePath>
      </DeploymentProjectContentOutput>
    </ItemGroup>
  </Target>

  <Target Name="CoreCompile" />

  <Target Name="StageArtifacts" DependsOnTargets="$(StageArtifactsDependsOn)" Condition=" '$(StageArtifacts)' == 'true' " />
</Project>
```

### Create ARM Template

Create `AzureResourceGroup/azuredeploy.json`:

```json
{
  "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentTemplate.json#",
  "contentVersion": "1.0.0.0",
  "parameters": {
    "projectName": {
      "type": "string",
      "defaultValue": "btu-bat",
      "metadata": {
        "description": "Name of the project"
      }
    },
    "environment": {
      "type": "string",
      "allowedValues": [
        "dev",
        "qa",
        "ua",
        "prod"
      ],
      "metadata": {
        "description": "Environment name (dev, qa, ua, prod)"
      }
    },
    "location": {
      "type": "string",
      "defaultValue": "[resourceGroup().location]",
      "metadata": {
        "description": "Location for all resources"
      }
    },
    "appServicePlanSku": {
      "type": "string",
      "defaultValue": "B1",
      "metadata": {
        "description": "The SKU of App Service Plan"
      }
    },
    "appServicePlanCapacity": {
      "type": "int",
      "defaultValue": 1,
      "metadata": {
        "description": "The instance count of App Service Plan"
      }
    },
    "sqlAdministratorLogin": {
      "type": "string",
      "metadata": {
        "description": "The administrator username of the SQL Server"
      }
    },
    "sqlAdministratorPassword": {
      "type": "securestring",
      "defaultValue": "[concat('Z', 'A', 'D', uniqueString(resourceGroup().id, subscription().id), 'f', 't', 'x', '!')]",
      "metadata": {
        "description": "The administrator password of the SQL Server"
      }
    },
    "sqlDatabaseTier": {
      "type": "string",
      "defaultValue": "Basic",
      "metadata": {
        "description": "The SKU/tier of the SQL Database (Basic, S0, S1, S2, P1, etc.)"
      }
    },
    "azureAdAdminObjectId": {
      "type": "string",
      "defaultValue": "0b81b530-6403-40e0-9ad0-539f795c4040",
      "metadata": {
        "description": "The Object ID of the Azure AD admin for SQL Server"
      }
    },
    "azureAdAdminLogin": {
      "type": "string",
      "defaultValue": "don.sartain_transformingdev.com#EXT#@donsartaintransformingdev.onmicrosoft.com",
      "metadata": {
        "description": "The login name (UPN) of the Azure AD admin for SQL Server"
      }
    }
  },
  "variables": {
    "appServicePlanName": "[concat(parameters('projectName'), '-asp-', parameters('environment'))]",
    "appServiceName": "[concat(parameters('projectName'), '-web-', parameters('environment'))]",
    "sqlServerName": "[concat(parameters('projectName'), '-sql-', parameters('environment'))]",
    "sqlDatabaseName": "[concat(parameters('projectName'), '-db-', parameters('environment'))]",
    "appInsightsName": "[concat(parameters('projectName'), '-web-', parameters('environment'))]",
    "keyVaultName": "[concat(parameters('projectName'), '-kv-', parameters('environment'))]"
  },
  "resources": [
    {
      "type": "Microsoft.Web/serverfarms",
      "apiVersion": "2022-03-01",
      "name": "[variables('appServicePlanName')]",
      "location": "[parameters('location')]",
      "sku": {
        "name": "[parameters('appServicePlanSku')]",
        "capacity": "[parameters('appServicePlanCapacity')]"
      },
      "kind": "app",
      "properties": {},
      "tags": {
        "Environment": "[parameters('environment')]",
        "Project": "[parameters('projectName')]"
      }
    },
    {
      "type": "Microsoft.Insights/components",
      "apiVersion": "2020-02-02",
      "name": "[variables('appInsightsName')]",
      "location": "[parameters('location')]",
      "kind": "web",
      "properties": {
        "Application_Type": "web",
        "Request_Source": "rest"
      },
      "tags": {
        "Environment": "[parameters('environment')]",
        "Project": "[parameters('projectName')]"
      }
    },
    {
      "type": "Microsoft.KeyVault/vaults",
      "apiVersion": "2023-02-01",
      "name": "[variables('keyVaultName')]",
      "location": "[parameters('location')]",
      "properties": {
        "sku": {
          "family": "A",
          "name": "standard"
        },
        "tenantId": "[subscription().tenantId]",
        "enabledForDeployment": true,
        "enabledForTemplateDeployment": true,
        "enabledForDiskEncryption": false,
        "enableRbacAuthorization": false,
        "enableSoftDelete": true,
        "softDeleteRetentionInDays": 90,
        "accessPolicies": [
          {
            "tenantId": "[subscription().tenantId]",
            "objectId": "[parameters('azureAdAdminObjectId')]",
            "permissions": {
              "secrets": [
                "get",
                "list"
              ]
            }
          }
        ]
      },
      "tags": {
        "Environment": "[parameters('environment')]",
        "Project": "[parameters('projectName')]"
      }
    },
    {
      "type": "Microsoft.KeyVault/vaults/secrets",
      "apiVersion": "2023-02-01",
      "name": "[concat(variables('keyVaultName'), '/SqlAdminPassword')]",
      "dependsOn": [
        "[resourceId('Microsoft.KeyVault/vaults', variables('keyVaultName'))]"
      ],
      "properties": {
        "value": "[parameters('sqlAdministratorPassword')]"
      }
    },
    {
      "type": "Microsoft.Web/sites",
      "apiVersion": "2022-03-01",
      "name": "[variables('appServiceName')]",
      "location": "[parameters('location')]",
      "dependsOn": [
        "[resourceId('Microsoft.Web/serverfarms', variables('appServicePlanName'))]",
        "[resourceId('Microsoft.Insights/components', variables('appInsightsName'))]",
        "[resourceId('Microsoft.Sql/servers/databases', variables('sqlServerName'), variables('sqlDatabaseName'))]"
      ],
      "kind": "app",
      "properties": {
        "serverFarmId": "[resourceId('Microsoft.Web/serverfarms', variables('appServicePlanName'))]",
        "siteConfig": {
          "netFrameworkVersion": "v8.0",
          "metadata": [
            {
              "name": "CURRENT_STACK",
              "value": "dotnet"
            }
          ],
          "alwaysOn": true,
          "ftpsState": "Disabled",
          "minTlsVersion": "1.2",
          "appSettings": [
            {
              "name": "APPINSIGHTS_INSTRUMENTATIONKEY",
              "value": "[reference(resourceId('Microsoft.Insights/components', variables('appInsightsName'))).InstrumentationKey]"
            },
            {
              "name": "APPLICATIONINSIGHTS_CONNECTION_STRING",
              "value": "[reference(resourceId('Microsoft.Insights/components', variables('appInsightsName'))).ConnectionString]"
            },
            {
              "name": "ApplicationInsightsAgent_EXTENSION_VERSION",
              "value": "~3"
            },
            {
              "name": "ASPNETCORE_ENVIRONMENT",
              "value": "[if(equals(parameters('environment'), 'dev'), 'Dev', if(equals(parameters('environment'), 'qa'), 'QA', if(equals(parameters('environment'), 'ua'), 'UA', 'Production')))]"
            }
          ],
          "connectionStrings": [
            {
              "name": "DefaultConnection",
              "connectionString": "[concat('Server=tcp:', reference(resourceId('Microsoft.Sql/servers', variables('sqlServerName'))).fullyQualifiedDomainName, ',1433;Initial Catalog=', variables('sqlDatabaseName'), ';Persist Security Info=False;User ID=', parameters('sqlAdministratorLogin'), ';Password=', parameters('sqlAdministratorPassword'), ';MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;')]",
              "type": "SQLAzure"
            }
          ]
        },
        "httpsOnly": true
      },
      "tags": {
        "Environment": "[parameters('environment')]",
        "Project": "[parameters('projectName')]"
      }
    },
    {
      "type": "Microsoft.Sql/servers",
      "apiVersion": "2022-05-01-preview",
      "name": "[variables('sqlServerName')]",
      "location": "[parameters('location')]",
      "dependsOn": [
        "[resourceId('Microsoft.KeyVault/vaults/secrets', variables('keyVaultName'), 'SqlAdminPassword')]"
      ],
      "properties": {
        "administratorLogin": "[parameters('sqlAdministratorLogin')]",
        "administratorLoginPassword": "[parameters('sqlAdministratorPassword')]",
        "version": "12.0",
        "minimalTlsVersion": "1.2",
        "publicNetworkAccess": "Enabled"
      },
      "tags": {
        "Environment": "[parameters('environment')]",
        "Project": "[parameters('projectName')]"
      }
    },
    {
      "type": "Microsoft.Sql/servers/databases",
      "apiVersion": "2022-05-01-preview",
      "name": "[concat(variables('sqlServerName'), '/', variables('sqlDatabaseName'))]",
      "location": "[parameters('location')]",
      "dependsOn": [
        "[resourceId('Microsoft.Sql/servers', variables('sqlServerName'))]"
      ],
      "sku": {
        "name": "[parameters('sqlDatabaseTier')]"
      },
      "properties": {
        "collation": "SQL_Latin1_General_CP1_CI_AS",
        "maxSizeBytes": 2147483648,
        "catalogCollation": "SQL_Latin1_General_CP1_CI_AS",
        "zoneRedundant": false,
        "readScale": "Disabled",
        "requestedBackupStorageRedundancy": "Local"
      },
      "tags": {
        "Environment": "[parameters('environment')]",
        "Project": "[parameters('projectName')]"
      }
    },
    {
      "type": "Microsoft.Sql/servers/firewallRules",
      "apiVersion": "2022-05-01-preview",
      "name": "[concat(variables('sqlServerName'), '/AllowAllAzureIps')]",
      "dependsOn": [
        "[resourceId('Microsoft.Sql/servers', variables('sqlServerName'))]"
      ],
      "properties": {
        "startIpAddress": "0.0.0.0",
        "endIpAddress": "0.0.0.0"
      }
    },
    {
      "type": "Microsoft.Sql/servers/administrators",
      "apiVersion": "2022-05-01-preview",
      "name": "[concat(variables('sqlServerName'), '/ActiveDirectory')]",
      "dependsOn": [
        "[resourceId('Microsoft.Sql/servers', variables('sqlServerName'))]"
      ],
      "properties": {
        "administratorType": "ActiveDirectory",
        "login": "[parameters('azureAdAdminLogin')]",
        "sid": "[parameters('azureAdAdminObjectId')]",
        "tenantId": "[subscription().tenantId]"
      }
    }
  ],
  "outputs": {
    "appServiceName": {
      "type": "string",
      "value": "[variables('appServiceName')]"
    },
    "appServiceUrl": {
      "type": "string",
      "value": "[concat('https://', reference(resourceId('Microsoft.Web/sites', variables('appServiceName'))).defaultHostName)]"
    },
    "sqlServerFqdn": {
      "type": "string",
      "value": "[reference(resourceId('Microsoft.Sql/servers', variables('sqlServerName'))).fullyQualifiedDomainName]"
    },
    "sqlDatabaseName": {
      "type": "string",
      "value": "[variables('sqlDatabaseName')]"
    },
    "appInsightsInstrumentationKey": {
      "type": "string",
      "value": "[reference(resourceId('Microsoft.Insights/components', variables('appInsightsName'))).InstrumentationKey]"
    },
    "keyVaultName": {
      "type": "string",
      "value": "[variables('keyVaultName')]"
    }
  }
}
```

### Create Environment Parameter Files

Create `AzureResourceGroup/azuredeploy.parameters.dev.json`:

```json
{
  "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentParameters.json#",
  "contentVersion": "1.0.0.0",
  "parameters": {
    "projectName": {
      "value": "btu-bat"
    },
    "environment": {
      "value": "dev"
    },
    "location": {
      "value": "Central US"
    },
    "appServicePlanSku": {
      "value": "B1"
    },
    "appServicePlanCapacity": {
      "value": 1
    },
    "sqlAdministratorLogin": {
      "value": "btubatadmin"
    },
    "sqlAdministratorPassword": {
      "value": "[concat('Z', 'A', 'D', uniqueString(resourceGroup().id, subscription().id, 'dev'), 'f', 't', 'x', '!')]"
    },
    "sqlDatabaseTier": {
      "value": "Basic"
    }
  }
}
```

Create `AzureResourceGroup/azuredeploy.parameters.qa.json`:

```json
{
  "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentParameters.json#",
  "contentVersion": "1.0.0.0",
  "parameters": {
    "projectName": {
      "value": "btu-bat"
    },
    "environment": {
      "value": "qa"
    },
    "location": {
      "value": "Central US"
    },
    "appServicePlanSku": {
      "value": "B1"
    },
    "appServicePlanCapacity": {
      "value": 1
    },
    "sqlAdministratorLogin": {
      "value": "btubatadmin"
    },
    "sqlAdministratorPassword": {
      "value": "[concat('Z', 'A', 'Q', uniqueString(resourceGroup().id, subscription().id, 'qa'), 'q', 'a', 'x', '!')]"
    },
    "sqlDatabaseTier": {
      "value": "Basic"
    }
  }
}
```

Create `AzureResourceGroup/azuredeploy.parameters.ua.json`:

```json
{
  "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentParameters.json#",
  "contentVersion": "1.0.0.0",
  "parameters": {
    "projectName": {
      "value": "btu-bat"
    },
    "environment": {
      "value": "ua"
    },
    "location": {
      "value": "Central US"
    },
    "appServicePlanSku": {
      "value": "B1"
    },
    "appServicePlanCapacity": {
      "value": 1
    },
    "sqlAdministratorLogin": {
      "value": "btubatadmin"
    },
    "sqlAdministratorPassword": {
      "value": "[concat('Z', 'A', 'U', uniqueString(resourceGroup().id, subscription().id, 'ua'), 'u', 'a', 'x', '!')]"
    },
    "sqlDatabaseTier": {
      "value": "Basic"
    }
  }
}
```

Create `AzureResourceGroup/azuredeploy.parameters.prod.json`:

```json
{
  "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentParameters.json#",
  "contentVersion": "1.0.0.0",
  "parameters": {
    "projectName": {
      "value": "btu-bat"
    },
    "environment": {
      "value": "prod"
    },
    "location": {
      "value": "Central US"
    },
    "appServicePlanSku": {
      "value": "B1"
    },
    "appServicePlanCapacity": {
      "value": 1
    },
    "sqlAdministratorLogin": {
      "value": "btubatadmin"
    },
    "sqlAdministratorPassword": {
      "value": "[concat('Z', 'A', 'P', uniqueString(resourceGroup().id, subscription().id, 'prod'), 'p', 'd', 'z', '!')]"
    },
    "sqlDatabaseTier": {
      "value": "Basic"
    }
  }
}
```

### Create Deployment Script

Create `AzureResourceGroup/Deploy-AzureResourceGroup.ps1`:

```powershell
#Requires -Version 3.0

Param(
    [string] [Parameter(Mandatory=$true)] $ResourceGroupLocation,
    [string] $ResourceGroupName = 'BTU.BAT',
    [switch] $UploadArtifacts,
    [string] $StorageAccountName,
    [string] $StorageContainerName = $ResourceGroupName.ToLowerInvariant() + '-stageartifacts',
    [string] $TemplateFile = 'azuredeploy.json',
    [string] $TemplateParametersFile = 'azuredeploy.parameters.json',
    [string] $ArtifactStagingDirectory = '.',
    [string] $DSCSourceFolder = 'DSC',
    [switch] $ValidateOnly
)

Set-Variable -Name DeploymentScriptVersion -Value "17.7.0" -Option Constant

try {
    [Microsoft.Azure.Common.Authentication.AzureSession]::ClientFactory.AddUserAgent("VSAzureTools-$UI$($host.name)".replace(' ','_'), $DeploymentScriptVersion)
} catch { }

try {
    $PSStyle.OutputRendering=[System.Management.Automation.OutputRendering]::PlainText;
} 
catch {}

Write-Host "PowerShell $($PSVersionTable.PSVersion.Major).$($PSVersionTable.PSVersion.Minor).$($PSVersionTable.PSVersion.Patch) from $PSHome"
if ($PSVersionTable.PSVersion.Major -lt 7) {
    throw "PowerShell 7.0 or higher is recommended for this version of the deployment script, see https://learn.microsoft.com/powershell/scripting/install/installing-powershell-on-windows to install"
}
if ((Get-Module -Name Az -ListAvailable | Measure-Object).Count -eq 0) {
    throw "This version of the deployment script requires the Azure PowerShell module (Az), see https://learn.microsoft.com/powershell/azure/install-azps-windows to install"
}

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 3

function Format-ValidationOutput {
    param ($ValidationOutput, [int] $Depth = 0)
    Set-StrictMode -Off
    return @($ValidationOutput | Where-Object { $_ -ne $null } | ForEach-Object { @('  ' * $Depth + ': ' + $_.Message) + @(Format-ValidationOutput @($_.Details) ($Depth + 1)) })
}

$OptionalParameters = New-Object -TypeName Hashtable
$TemplateFile = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, $TemplateFile))
$TemplateParametersFile = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, $TemplateParametersFile))

if ($UploadArtifacts) {
    Write-Host "Uploading artifacts..."

    # Convert relative paths to absolute paths if needed
    $ArtifactStagingDirectory = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, $ArtifactStagingDirectory))
    $DSCSourceFolder = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, $DSCSourceFolder))

    # Parse the parameter file and update the values of artifacts location and artifacts location SAS token if they are present
    $JsonParameters = Get-Content $TemplateParametersFile -Raw | ConvertFrom-Json
    if ($null -ne ($JsonParameters | Get-Member -Type NoteProperty 'parameters')) {
        $JsonParameters = $JsonParameters.parameters
    }
    $ArtifactsLocationName = '_artifactsLocation'
    $ArtifactsLocationSasTokenName = '_artifactsLocationSasToken'
    $OptionalParameters[$ArtifactsLocationName] = $JsonParameters | Select-Object -Expand $ArtifactsLocationName -ErrorAction Ignore | Select-Object -Expand 'value' -ErrorAction Ignore
    $OptionalParameters[$ArtifactsLocationSasTokenName] = $JsonParameters | Select-Object -Expand $ArtifactsLocationSasTokenName -ErrorAction Ignore | Select-Object -Expand 'value' -ErrorAction Ignore

    # Create DSC configuration archive
    if (Test-Path $DSCSourceFolder) {
        $DSCSourceFilePaths = @(Get-ChildItem $DSCSourceFolder -File -Filter '*.ps1' | ForEach-Object -Process {$_.FullName})
        foreach ($DSCSourceFilePath in $DSCSourceFilePaths) {
            $DSCArchiveFilePath = $DSCSourceFilePath.Substring(0, $DSCSourceFilePath.Length - 4) + '.zip'
            Publish-AzVMDscConfiguration $DSCSourceFilePath -OutputArchivePath $DSCArchiveFilePath -Force -Verbose
        }
    }

    # Create a storage account name if none was provided
    if ($StorageAccountName -eq '') {
        $StorageAccountName = 'stage' + ((Get-AzContext).Subscription.SubscriptionId).Replace('-', '').substring(0, 19)
    }

    $StorageAccount = (Get-AzStorageAccount | Where-Object{$_.StorageAccountName -eq $StorageAccountName})

    # Create the storage account if it doesn't already exist
    if ($null -eq $StorageAccount) {
        $StorageResourceGroupName = 'ARM_Deploy_Staging'
        New-AzResourceGroup -Location "$ResourceGroupLocation" -Name $StorageResourceGroupName -Force
        $StorageAccount = New-AzStorageAccount -StorageAccountName $StorageAccountName -Type 'Standard_LRS' -ResourceGroupName $StorageResourceGroupName -Location "$ResourceGroupLocation"
    }

    # Generate the value for artifacts location if it is not provided in the parameter file
    if ($null -eq $OptionalParameters[$ArtifactsLocationName]) {
        $OptionalParameters[$ArtifactsLocationName] = $StorageAccount.Context.BlobEndPoint + $StorageContainerName + '/'
    }

    # Copy files from the local storage staging location to the storage account container
    New-AzStorageContainer -Name $StorageContainerName -Context $StorageAccount.Context -ErrorAction SilentlyContinue *>&1

    $ArtifactFilePaths = Get-ChildItem $ArtifactStagingDirectory -Recurse -File | ForEach-Object -Process {$_.FullName}
    foreach ($SourcePath in $ArtifactFilePaths) {
        $Blob = Set-AzStorageBlobContent -File $SourcePath -Blob $SourcePath.Substring($ArtifactStagingDirectory.length + 1) `
            -Container $StorageContainerName -Context $StorageAccount.Context -Force
        Write-Host "  Uploaded: $($Blob.Name)"
    }

    # Generate a 4 hour SAS token for the artifacts location if one was not provided in the parameters file
    if ($null -eq $OptionalParameters[$ArtifactsLocationSasTokenName]) {
        $OptionalParameters[$ArtifactsLocationSasTokenName] = ConvertTo-SecureString -AsPlainText -Force `
            (New-AzStorageContainerSASToken -Container $StorageContainerName -Context $StorageAccount.Context -Permission r -ExpiryTime (Get-Date).AddHours(4))
    }
}

# Create the resource group only when it doesn't already exist
if ($null -eq (Get-AzResourceGroup -Name $ResourceGroupName -Location $ResourceGroupLocation -Verbose -ErrorAction SilentlyContinue)) {
    Write-Host "Creating resource group $ResourceGroupName..."
    New-AzResourceGroup -Name $ResourceGroupName -Location $ResourceGroupLocation -Verbose -Force -ErrorAction Stop
}

if ($ValidateOnly) {
    Write-Host "Validating..."
    $ErrorMessages = Format-ValidationOutput (Test-AzResourceGroupDeployment -ResourceGroupName $ResourceGroupName `
                                                                                  -TemplateFile $TemplateFile `
                                                                                  -TemplateParameterFile $TemplateParametersFile `
                                                                                  @OptionalParameters)
    if ($ErrorMessages) {
        Write-Output '', 'Validation returned the following errors:', @($ErrorMessages), '', 'Template is invalid.'
    }
    else {
        Write-Output '', 'Template is valid.'
    }
}
else {
    Write-Host "Deploying..."
    New-AzResourceGroupDeployment -Name ((Get-ChildItem $TemplateFile).BaseName + '-' + ((Get-Date).ToUniversalTime()).ToString('MMdd-HHmm')) `
                                       -ResourceGroupName $ResourceGroupName `
                                       -TemplateFile $TemplateFile `
                                       -TemplateParameterFile $TemplateParametersFile `
                                       @OptionalParameters `
                                       -Force -Verbose `
                                       -ErrorVariable ErrorMessages
    if ($ErrorMessages) {
        Write-Output '', 'Template deployment returned the following errors:', @(@($ErrorMessages) | ForEach-Object { $_.Exception.Message.TrimEnd("`r`n") })
    }
}

 Write-Host "End of script."
```

Navigate back to the solution root:

```bash
cd ..
```

## Step 4: Create Core Projects

### Create Domain Project (Shared Layer)

```bash
dotnet new classlib -n ai-api-template.Domain -f net8.0
dotnet sln add ai-api-template.Domain/ai-api-template.Domain.csproj
```

Edit `ai-api-template.Domain/ai-api-template.Domain.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Http" Version="2.2.2" />
  </ItemGroup>

</Project>
```

Create directory structure within Domain:
```bash
cd ai-api-template.Domain
mkdir Common
mkdir Admin
mkdir Automation
mkdir UserManagement
cd ..
```

Delete the default `Class1.cs` file.

### Create Entities Project

```bash
dotnet new classlib -n ai-api-template.Entities -f net8.0
dotnet sln add ai-api-template.Entities/ai-api-template.Entities.csproj
```

Edit `ai-api-template.Entities/ai-api-template.Entities.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

Create directory structure:
```bash
cd ai-api-template.Entities
mkdir Common
mkdir UserManagement
mkdir AppRoleManagement
mkdir UserRoleManagement
cd ..
```

Delete the default `Class1.cs` file.

### Create Data Project

```bash
dotnet new classlib -n ai-api-template.Data -f net8.0
dotnet sln add ai-api-template.Data/ai-api-template.Data.csproj
```

Edit `ai-api-template.Data/ai-api-template.Data.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="AutoMapper" Version="13.0.1" />
    <PackageReference Include="LinqKit.Microsoft.EntityFrameworkCore" Version="8.1.2" />
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Abstractions" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Analyzers" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Relational" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>

  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.Domain\ai-api-template.Domain.csproj" />
  </ItemGroup>

  <ItemGroup>
    <Folder Include="Migrations\" />
  </ItemGroup>

</Project>
```

Create directory structure:
```bash
cd ai-api-template.Data
mkdir Context
mkdir Models
mkdir Migrations
cd ..
```

Delete the default `Class1.cs` file.

### Create Repositories Project

```bash
dotnet new classlib -n ai-api-template.Repositories -f net8.0
dotnet sln add ai-api-template.Repositories/ai-api-template.Repositories.csproj
```

Edit `ai-api-template.Repositories/ai-api-template.Repositories.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Azure.Storage.Blobs" Version="12.21.0" />
    <PackageReference Include="Microsoft.Identity.Client" Version="4.65.0" />
    <PackageReference Include="Microsoft.Identity.Web" Version="3.2.0" />
    <PackageReference Include="Microsoft.Identity.Web.MicrosoftGraph" Version="3.2.0" />
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.Data\ai-api-template.Data.csproj" />
    <ProjectReference Include="..\ai-api-template.Domain\ai-api-template.Domain.csproj" />
    <ProjectReference Include="..\ai-api-template.Entities\ai-api-template.Entities.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>

</Project>
```

Create directory structure:
```bash
cd ai-api-template.Repositories
mkdir Interfaces
mkdir Implementation
cd ..
```

Delete the default `Class1.cs` file.

### Create Managers Project

```bash
dotnet new classlib -n ai-api-template.Managers -f net8.0
dotnet sln add ai-api-template.Managers/ai-api-template.Managers.csproj
```

Edit `ai-api-template.Managers/ai-api-template.Managers.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.Entities\ai-api-template.Entities.csproj" />
    <ProjectReference Include="..\ai-api-template.Repositories\ai-api-template.Repositories.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>

</Project>
```

Create directory structure:
```bash
cd ai-api-template.Managers
mkdir Interfaces
mkdir Implementation
cd ..
```

Delete the default `Class1.cs` file.

## Step 4: Create DependencyResolution Project

```bash
dotnet new classlib -n ai-api-template.DependencyResolution -f net8.0
dotnet sln add ai-api-template.DependencyResolution/ai-api-template.DependencyResolution.csproj
```

Edit `ai-api-template.DependencyResolution/ai-api-template.DependencyResolution.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  
  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>
  
  <ItemGroup>
    <PackageReference Include="Autofac" Version="8.1.0" />
    <PackageReference Include="Autofac.Extensions.DependencyInjection" Version="10.0.0" />
    <PackageReference Include="AutoMapper" Version="13.0.1" />
    <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
    <PackageReference Include="Azure.Storage.Blobs" Version="12.21.0" />
    <PackageReference Include="Azure.Storage.Common" Version="12.20.0" />
    <PackageReference Include="Azure.Storage.Files.Shares" Version="12.20.0" />
    <PackageReference Include="Azure.Storage.Queues" Version="12.19.0" />
    <PackageReference Include="Microsoft.ApplicationInsights.AspNetCore" Version="2.22.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication" Version="2.2.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.Abstractions" Version="2.2.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.OpenIdConnect" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.Extensions.Azure" Version="1.7.5" />
    <PackageReference Include="Microsoft.Identity.Web" Version="3.2.0" />
    <PackageReference Include="Microsoft.Identity.Web.UI" Version="3.2.0" />
    <PackageReference Include="NLog" Version="5.3.4" />
    <PackageReference Include="NLog.Extensions.Logging" Version="5.3.14" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.8.1" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.Data\ai-api-template.Data.csproj">
      <PrivateAssets>ai-api-template.Data</PrivateAssets>
    </ProjectReference>
    <ProjectReference Include="..\ai-api-template.Domain\ai-api-template.Domain.csproj" />
    <ProjectReference Include="..\ai-api-template.Entities\ai-api-template.Entities.csproj" />
    <ProjectReference Include="..\ai-api-template.Managers\ai-api-template.Managers.csproj" />
    <ProjectReference Include="..\ai-api-template.Repositories\ai-api-template.Repositories.csproj" />
  </ItemGroup>

</Project>
```

Create directory structure and files:
```bash
cd ai-api-template.DependencyResolution
mkdir Automapper
mkdir Logger
cd ..
```

Delete the default `Class1.cs` file.

### Create DependencyRegistrar.cs

Create `ai-api-template.DependencyResolution/DependencyRegistrar.cs`:

```csharp
using Autofac;
using Microsoft.Extensions.Logging;

namespace ai_api_template.DependencyResolution
{
    public class DependencyRegistrar : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            try
            {
                // Register repositories
                // builder.RegisterType<YourRepository>().As<IYourRepository>();
                
                // Register managers
                // builder.RegisterType<YourManager>().As<IYourManager>();

                // Register logging adapter
                builder.RegisterType<MicrosoftLoggingAdapter>()
                    .As<Logger.ILogger>()
                    .WithParameter((pi, c) => pi.ParameterType == typeof(Microsoft.Extensions.Logging.ILogger),
                                   (pi, c) => c.Resolve<ILoggerFactory>().CreateLogger(""));
            }
            catch (Exception ex)
            {
                // Log exception if needed
                throw;
            }
        }
    }
}
```

### Create Startup.cs

Create `ai-api-template.DependencyResolution/Startup.cs`:

```csharp
using Azure.Core.Extensions;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Microsoft.OpenApi.Models;
using Autofac;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Cors.Infrastructure;

namespace ai_api_template.DependencyResolution
{
    public class Startup
    {
        private ILogger _logger;

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            try
            {
                services.AddApplicationInsightsTelemetry();

                var serviceProvider = services.BuildServiceProvider();
                _logger = serviceProvider.GetService<ILogger<Startup>>();

                _logger.LogInformation("Entered API Startup");

                // Add DbContexts
                // services.AddDbContext<YourDbContext>(options => 
                //     options.UseSqlServer(Configuration.GetConnectionString("YourDb"), 
                //     b => b.MigrationsAssembly("ai-api-template.Data")));

                services.AddAutoMapper(typeof(Startup).Assembly);

                services.AddControllers();

                services.Configure<FormOptions>(o =>
                {
                    o.ValueLengthLimit = int.MaxValue;
                    o.MultipartBodyLengthLimit = int.MaxValue;
                    o.MemoryBufferThreshold = int.MaxValue;
                });

                // Add Azure Blob Storage if needed
                // services.AddScoped(_ => new BlobServiceClient(Configuration.GetConnectionString("AzureBlobStorage")));

                #region Swagger

                services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AI API Template", Version = "v1" });
                });

                #endregion

                // Configure Azure AD Authentication
                services.AddMicrosoftIdentityWebApiAuthentication(Configuration, configSectionName: "AzureAd")
                    .EnableTokenAcquisitionToCallDownstreamApi()
                    .AddInMemoryTokenCaches();
                services.AddAuthorization();
                services.AddMicrosoftGraph();

                services.AddCors(options =>
                {
                    options.AddPolicy(name: "_myAllowSpecificOrigins",
                        builder =>
                        {
                            SetCorsPolicy(builder);
                        });
                });

                // Configure Azure Clients if needed
                // services.AddAzureClients(builder =>
                // {
                //     builder.AddBlobServiceClient(Configuration["ConnectionStrings:AzureBlobStorage:blob"], preferMsi: true);
                //     builder.AddQueueServiceClient(Configuration["ConnectionStrings:AzureBlobStorage:queue"], preferMsi: true);
                // });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API Startup failed");
                throw;
            }
        }

        private void SetCorsPolicy(CorsPolicyBuilder builder)
        {
            string[]? deployedWebUrls = Configuration.GetValue<string>("CorsAllowedUrls:DeployedBlazorURLs")?.ToString()?.Split(',');

            if (deployedWebUrls != null && deployedWebUrls.Length > 0)
            {
                Array.ForEach(deployedWebUrls, url => _logger.LogInformation($"CorsAllowedUrls.DeployedBlazorURL: {url}"));
            }

            string localURL = Configuration.GetValue<string>("CorsAllowedUrls:LocalBlazorURL") ?? "https://localhost:7000";

            _logger.LogInformation($"CorsAllowedUrls.LocalBlazorURL: {localURL}");

            if (deployedWebUrls != null && deployedWebUrls.Length > 0 && !String.IsNullOrWhiteSpace(deployedWebUrls[0]))
            {
                builder.WithOrigins(deployedWebUrls);
            }
            else
            {
                builder.WithOrigins(localURL);
            }
            
            builder.AllowAnyHeader()
                .WithMethods("GET", "PUT", "POST", "DELETE", "PATCH", "OPTIONS", "FETCH")
                .AllowCredentials()
                .SetPreflightMaxAge(TimeSpan.FromMilliseconds(3600));
        }

        // ConfigureContainer is where you can register things directly
        // with Autofac. This runs after ConfigureServices so the things
        // here will override registrations made in ConfigureServices.
        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.RegisterModule(new DependencyRegistrar());
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment() || env.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AI API Template V1");
                });
            }

            app.UseRouting();
            app.UseStaticFiles();

            app.UseCors("_myAllowSpecificOrigins");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }

    internal static class StartupExtensions
    {
        public static IAzureClientBuilder<BlobServiceClient, BlobClientOptions> AddBlobServiceClient(
            this AzureClientFactoryBuilder builder, string serviceUriOrConnectionString, bool preferMsi)
        {
            if (preferMsi && Uri.TryCreate(serviceUriOrConnectionString, UriKind.Absolute, out Uri serviceUri))
            {
                return builder.AddBlobServiceClient(serviceUri);
            }
            else
            {
                return builder.AddBlobServiceClient(serviceUriOrConnectionString);
            }
        }
        
        public static IAzureClientBuilder<QueueServiceClient, QueueClientOptions> AddQueueServiceClient(
            this AzureClientFactoryBuilder builder, string serviceUriOrConnectionString, bool preferMsi)
        {
            if (preferMsi && Uri.TryCreate(serviceUriOrConnectionString, UriKind.Absolute, out Uri serviceUri))
            {
                return builder.AddQueueServiceClient(serviceUri);
            }
            else
            {
                return builder.AddQueueServiceClient(serviceUriOrConnectionString);
            }
        }
    }
}
```

### Create Logger Files

Create `ai-api-template.DependencyResolution/Logger/ILogger.cs`:

```csharp
namespace ai_api_template.DependencyResolution.Logger
{
    public interface ILogger
    {
        void Log(LogEntry entry);
    }
}
```

Create `ai-api-template.DependencyResolution/Logger/LogEntry.cs`:

```csharp
namespace ai_api_template.DependencyResolution.Logger
{
    public enum LoggingEventType { Debug, Information, Warning, Error, Fatal };

    public struct LogEntry
    {
        public LoggingEventType Severity { get; }
        public string Message { get; }
        public Exception Exception { get; }

        public LogEntry(LoggingEventType severity, string msg, Exception ex = null)
        {
            if (msg is null) throw new ArgumentNullException(nameof(msg));
            if (msg == string.Empty) throw new ArgumentException("Message cannot be empty", nameof(msg));

            this.Severity = severity;
            this.Message = msg;
            this.Exception = ex;
        }
    }
}
```

Create `ai-api-template.DependencyResolution/Logger/MicrosoftLoggingAdapter.cs`:

```csharp
using Microsoft.Extensions.Logging;

namespace ai_api_template.DependencyResolution.Logger
{
    public class MicrosoftLoggingAdapter : ILogger
    {
        private readonly Microsoft.Extensions.Logging.ILogger m_Adaptee;

        public MicrosoftLoggingAdapter(Microsoft.Extensions.Logging.ILogger adaptee)
        {
            m_Adaptee = adaptee;
        }

        public void Log(LogEntry entry)
        {
            if (entry.Severity == LoggingEventType.Debug)
            {
                m_Adaptee.LogDebug(entry.Exception, entry.Message);
            }
            else if (entry.Severity == LoggingEventType.Information)
            {
                m_Adaptee.LogInformation(entry.Exception, entry.Message);
            }
            else if (entry.Severity == LoggingEventType.Warning)
            {
                m_Adaptee.LogWarning(entry.Message, entry.Exception);
            }
            else if (entry.Severity == LoggingEventType.Error)
            {
                m_Adaptee.LogError(entry.Message, entry.Exception);
            }
            else
            {
                m_Adaptee.LogCritical(entry.Message, entry.Exception);
            }
        }
    }
}
```

### Create AutoMapper Profile Example

Create `ai-api-template.DependencyResolution/Automapper/CommonProfile.cs`:

```csharp
using AutoMapper;

namespace ai_api_template.DependencyResolution.Automapper
{
    public class CommonProfile : Profile
    {
        public CommonProfile()
        {
            // Add your AutoMapper mappings here
            // Example:
            // CreateMap<SourceDto, DestinationEntity>().ReverseMap();
        }
    }
}
```

## Step 5: Create API Project

```bash
dotnet new webapi -n ai-api-template.API -f net8.0
dotnet sln add ai-api-template.API/ai-api-template.API.csproj
```

Edit `ai-api-template.API/ai-api-template.API.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <GenerateDocumentationFile>True</GenerateDocumentationFile>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Autofac" Version="8.1.0" />
    <PackageReference Include="Autofac.Extensions.DependencyInjection" Version="10.0.0" />
    <PackageReference Include="AutoMapper" Version="13.0.1" />
    <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.0.1" />
    <PackageReference Include="Azure.Storage.Blobs" Version="12.21.0" />
    <PackageReference Include="Azure.Storage.Common" Version="12.20.0" />
    <PackageReference Include="Azure.Storage.Files.Shares" Version="12.20.0" />
    <PackageReference Include="Azure.Storage.Queues" Version="12.19.0" />
    <PackageReference Include="Microsoft.ApplicationInsights.AspNetCore" Version="2.22.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication" Version="2.2.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.Abstractions" Version="2.2.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.OpenIdConnect" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.Extensions.Azure" Version="1.7.5" />
    <PackageReference Include="Microsoft.Identity.Web" Version="3.2.0" />
    <PackageReference Include="Microsoft.Identity.Web.UI" Version="3.2.0" />
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
    <PackageReference Include="NLog" Version="5.3.4" />
    <PackageReference Include="NLog.Extensions.Logging" Version="5.3.14" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.8.1" />
  </ItemGroup>

  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.DependencyResolution\ai-api-template.DependencyResolution.csproj">
      <PrivateAssets></PrivateAssets>
    </ProjectReference>
    <ProjectReference Include="..\ai-api-template.Domain\ai-api-template.Domain.csproj" />
    <ProjectReference Include="..\ai-api-template.Entities\ai-api-template.Entities.csproj" />
    <ProjectReference Include="..\ai-api-template.Managers\ai-api-template.Managers.csproj" />
  </ItemGroup>

</Project>
```

Create controller directory structure:
```bash
cd ai-api-template.API
mkdir Controllers
mkdir Controllers\Common
mkdir Controllers\Admin
mkdir Controllers\UserManagement
cd ..
```

### Replace Program.cs

Replace the content of `ai-api-template.API/Program.cs`:

```csharp
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using ai_api_template.DependencyResolution;

namespace ai_api_template.API;

public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .UseServiceProviderFactory(new AutofacServiceProviderFactory())
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder
                    .UseStartup<Startup>()
                    .UseSetting(WebHostDefaults.ApplicationKey, typeof(Program).GetTypeInfo().Assembly.FullName);
            });
}
```

### Update appsettings.json

Edit `ai-api-template.API/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "YourDb": "Server=localhost;Database=YourDatabase;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "AzureAd": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
    "ClientSecret": "your-client-secret",
    "Audience": "your-audience"
  },
  "CorsAllowedUrls": {
    "LocalBlazorURL": "https://localhost:7000",
    "DeployedBlazorURLs": ""
  }
}
```

## Step 6: Create Test Projects

### Create API Unit Tests Project

```bash
dotnet new xunit -n ai-api-template.UnitTests.Api -f net8.0
dotnet sln add ai-api-template.UnitTests.Api/ai-api-template.UnitTests.Api.csproj
```

Edit `ai-api-template.UnitTests.Api/ai-api-template.UnitTests.Api.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="AutoMapper" Version="13.0.1" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.11.0" />
    <PackageReference Include="Moq" Version="4.20.72" />
    <PackageReference Include="xunit" Version="2.9.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="coverlet.collector" Version="6.0.2">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.API\ai-api-template.API.csproj" />
    <ProjectReference Include="..\ai-api-template.DependencyResolution\ai-api-template.DependencyResolution.csproj" />
    <ProjectReference Include="..\ai-api-template.Domain\ai-api-template.Domain.csproj" />
    <ProjectReference Include="..\ai-api-template.Entities\ai-api-template.Entities.csproj" />
    <ProjectReference Include="..\ai-api-template.Managers\ai-api-template.Managers.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>

</Project>
```

### Create Repositories Unit Tests Project

```bash
dotnet new xunit -n ai-api-template.UnitTests.Repositories -f net8.0
dotnet sln add ai-api-template.UnitTests.Repositories/ai-api-template.UnitTests.Repositories.csproj
```

Edit `ai-api-template.UnitTests.Repositories/ai-api-template.UnitTests.Repositories.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="AutoMapper" Version="13.0.1" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.11.0" />
    <PackageReference Include="Moq" Version="4.20.72" />
    <PackageReference Include="xunit" Version="2.9.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="coverlet.collector" Version="6.0.2">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.Data\ai-api-template.Data.csproj" />
    <ProjectReference Include="..\ai-api-template.Entities\ai-api-template.Entities.csproj" />
    <ProjectReference Include="..\ai-api-template.Repositories\ai-api-template.Repositories.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>

</Project>
```

### Create Managers Unit Tests Project

```bash
dotnet new xunit -n ai-api-template.UnitTests.Managers -f net8.0
dotnet sln add ai-api-template.UnitTests.Managers/ai-api-template.UnitTests.Managers.csproj
```

Edit `ai-api-template.UnitTests.Managers/ai-api-template.UnitTests.Managers.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="AutoMapper" Version="13.0.1" />
    <PackageReference Include="Moq" Version="4.20.72" />
    <PackageReference Include="xunit" Version="2.9.2" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.11.0" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="coverlet.collector" Version="6.0.2">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.Entities\ai-api-template.Entities.csproj" />
    <ProjectReference Include="..\ai-api-template.Managers\ai-api-template.Managers.csproj" />
  </ItemGroup>

  <PropertyGroup>
    <DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
  </PropertyGroup>

</Project>
```

## Step 7: (Optional) Create Blazor WebAssembly Project

```bash
dotnet new blazorwasm -n ai-api-template.Blazor -f net8.0
dotnet sln add ai-api-template.Blazor/ai-api-template.Blazor.csproj
```

Edit `ai-api-template.Blazor/ai-api-template.Blazor.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">
  
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  
  <ItemGroup>
    <PackageReference Include="Microsoft.ApplicationInsights.AspNetCore" Version="2.22.0" />
    <PackageReference Include="Microsoft.AspNetCore.Components.Authorization" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.Authentication" Version="8.0.0" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.DevServer" Version="8.0.0" PrivateAssets="all" />
    <PackageReference Include="Microsoft.Authentication.WebAssembly.Msal" Version="8.0.0" />
    <PackageReference Include="Microsoft.Extensions.Identity.Core" Version="8.0.0" />
    <PackageReference Include="Microsoft.Graph" Version="5.60.0" />
    <PackageReference Include="Microsoft.Identity.Client.Extensions.Msal" Version="4.65.0" />
    <PackageReference Include="Microsoft.Extensions.Http" Version="8.0.0" />
    <PackageReference Include="NLog" Version="5.3.4" />
    <PackageReference Include="NLog.Extensions.Logging" Version="5.3.14" />
  </ItemGroup>
  
  <ItemGroup>
    <ProjectReference Include="..\ai-api-template.Domain\ai-api-template.Domain.csproj" />
  </ItemGroup>
  
</Project>
```

## Step 8: Organize Solution into Solution Folders

Edit the `ai-api-template.sln` file to organize projects into solution folders. After the project definitions, add the following sections:

```
Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "API Projects", "API Projects", "{GUID1}"
EndProject
Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "Test Projects", "Test Projects", "{GUID2}"
EndProject
Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "Shared Projects", "Shared Projects", "{GUID3}"
EndProject
Project("{2150E333-8FDC-42A3-9474-1A3956D46DE8}") = "Solution Items", "Solution Items", "{GUID4}"
EndProject
```

And in the `GlobalSection(NestedProjects)` section, add:

```
GlobalSection(NestedProjects) = preSolution
    {API.GUID} = {GUID1}
    {Data.GUID} = {GUID1}
    {DependencyResolution.GUID} = {GUID1}
    {Managers.GUID} = {GUID1}
    {Domain.GUID} = {GUID3}
    {Entities.GUID} = {GUID3}
    {Repositories.GUID} = {GUID3}
    {UnitTests.Api.GUID} = {GUID2}
    {UnitTests.Repositories.GUID} = {GUID2}
    {UnitTests.Managers.GUID} = {GUID2}
EndGlobalSection
```

Replace `{GUID1}`, `{GUID2}`, etc. with the actual GUIDs generated in your solution file.

## Step 9: Build and Verify

```bash
# Restore all packages
dotnet restore

# Build the entire solution
dotnet build

# Run tests
dotnet test
```

## Step 10: Additional Configuration

### Configure Launch Settings

Edit `ai-api-template.API/Properties/launchSettings.json`:

```json
{
  "$schema": "http://json.schemastore.org/launchsettings.json",
  "profiles": {
    "ai_api_template.API": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## Project Dependencies Summary

```
ai-api-template.API
├── ai-api-template.DependencyResolution (PrivateAssets: none)
├── ai-api-template.Domain
├── ai-api-template.Entities
└── ai-api-template.Managers

ai-api-template.DependencyResolution
├── ai-api-template.Data (PrivateAssets: all)
├── ai-api-template.Domain
├── ai-api-template.Entities
├── ai-api-template.Managers
└── ai-api-template.Repositories

ai-api-template.Managers
├── ai-api-template.Entities
└── ai-api-template.Repositories

ai-api-template.Repositories
├── ai-api-template.Data
├── ai-api-template.Domain
└── ai-api-template.Entities

ai-api-template.Data
└── ai-api-template.Domain

ai-api-template.Domain
└── (no dependencies)

ai-api-template.Entities
└── (no dependencies)

Test Projects:
ai-api-template.UnitTests.Api
├── ai-api-template.API
├── ai-api-template.DependencyResolution
├── ai-api-template.Domain
├── ai-api-template.Entities
└── ai-api-template.Managers

ai-api-template.UnitTests.Repositories
├── ai-api-template.Data
├── ai-api-template.Entities
└── ai-api-template.Repositories

ai-api-template.UnitTests.Managers
├── ai-api-template.Entities
└── ai-api-template.Managers
```

## Key Features

1. **Clean Architecture**: Separation of concerns with distinct layers
2. **Dependency Injection**: Autofac container for IoC
3. **AutoMapper**: Object-to-object mapping
4. **Entity Framework Core**: ORM for database access
5. **Swagger/OpenAPI**: API documentation
6. **Azure Integration**: Ready for Azure AD, Blob Storage, and other services
7. **Unit Testing**: xUnit test projects with Moq
8. **CORS Configuration**: Flexible CORS policy management
9. **Logging**: NLog integration with custom adapter pattern
10. **DisableTransitiveProjectReferences**: Set to true for better dependency control

## Next Steps

1. Implement your domain models in the Domain project
2. Create entity models in the Entities project
3. Set up Entity Framework DbContext in the Data project
4. Implement repositories in the Repositories project
5. Create business logic in the Managers project
6. Build API controllers in the API project
7. Write unit tests for all layers
8. Configure Azure AD authentication with your tenant details
9. Set up your database connection strings
10. Implement AutoMapper profiles for your entities

## Notes

- All project files include `<DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>` as required
- The solution uses .NET 8.0 as the target framework
- Both Program.cs and Startup.cs are preserved in their respective locations
- The DependencyResolution project contains all startup configuration including Autofac, AutoMapper profiles, and custom logging adapters
- Azure-related packages are included but can be removed if not needed
- Replace placeholder values (tenant IDs, client IDs, connection strings) with your actual values

## Troubleshooting

- If you encounter namespace issues, ensure all project references are correct
- For authentication issues, verify Azure AD configuration in appsettings.json
- If builds fail, check that all NuGet packages are restored: `dotnet restore`
- For transitive dependency issues, verify that DisableTransitiveProjectReferences is set correctly

## Azure Deployment

The AzureResourceGroup project contains ARM templates and PowerShell scripts for deploying the infrastructure to Azure.

### Deployment Resources

The ARM template deploys the following Azure resources:

- **App Service Plan** - Hosting plan for the web application
- **App Service** - Web application hosting
- **SQL Server** - Azure SQL Server instance
- **SQL Database** - Application database
- **Application Insights** - Application monitoring and telemetry
- **Key Vault** - Secure storage for secrets and credentials

### Deploying to Azure

To deploy the infrastructure to Azure:

1. **Install Prerequisites**:
   - Install Azure PowerShell module: `Install-Module -Name Az -AllowClobber -Scope CurrentUser`
   - Ensure PowerShell 7.0 or higher is installed

2. **Login to Azure**:
   ```powershell
   Connect-AzAccount
   Set-AzContext -SubscriptionId "your-subscription-id"
   ```

3. **Deploy to a specific environment**:
   
   Navigate to the AzureResourceGroup directory and run:

   ```powershell
   # For Development environment
   .\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "BTU-BAT-DEV" -TemplateParametersFile "azuredeploy.parameters.dev.json"

   # For QA environment
   .\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "BTU-BAT-QA" -TemplateParametersFile "azuredeploy.parameters.qa.json"

   # For UA (User Acceptance) environment
   .\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "BTU-BAT-UA" -TemplateParametersFile "azuredeploy.parameters.ua.json"

   # For Production environment
   .\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "BTU-BAT-PROD" -TemplateParametersFile "azuredeploy.parameters.prod.json"
   ```

4. **Validate template without deploying**:
   ```powershell
   .\Deploy-AzureResourceGroup.ps1 -ResourceGroupLocation "Central US" -ResourceGroupName "BTU-BAT-DEV" -TemplateParametersFile "azuredeploy.parameters.dev.json" -ValidateOnly
   ```

### Customizing Azure Resources

To customize the Azure resources:

1. **Modify ARM Template** - Edit `azuredeploy.json` to add or modify resources
2. **Update Parameters** - Edit environment-specific parameter files (`azuredeploy.parameters.*.json`) to change configuration values:
   - **projectName** - Change the prefix for resource names
   - **appServicePlanSku** - Change App Service Plan tier (B1, B2, S1, P1V2, etc.)
   - **sqlDatabaseTier** - Change SQL Database tier (Basic, S0, S1, P1, etc.)
   - **azureAdAdminObjectId** - Update Azure AD admin Object ID for SQL Server
   - **azureAdAdminLogin** - Update Azure AD admin login UPN

3. **Environment-Specific Configuration**:
   - **dev** - Development environment with basic resources
   - **qa** - Quality Assurance environment for testing
   - **ua** - User Acceptance environment for client validation
   - **prod** - Production environment with production-grade settings

### Post-Deployment Steps

After deploying the Azure infrastructure:

1. **Update Connection Strings** - Copy the SQL Server connection string from Azure Portal to your appsettings files
2. **Configure App Settings** - Set additional environment variables in the App Service Configuration
3. **Deploy Application Code** - Use Visual Studio Publish, Azure DevOps, or GitHub Actions to deploy your application
4. **Run Database Migrations** - Execute Entity Framework migrations against the Azure SQL Database
5. **Configure Azure AD Authentication** - Update the application's Azure AD app registration with the App Service URL
