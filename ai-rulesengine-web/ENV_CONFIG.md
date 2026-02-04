# Configuration for CI/CD

This project uses a JSON configuration file with Azure DevOps' built-in variable substitution, working exactly like appSettings.json in .NET projects.

## Configuration Files

- **`public/config.json`** - Base configuration file (committed, empty values)
- **`public/config.local.json`** - Local development overrides (gitignored)

## Local Development Setup

The `config.local.json` file is already created for local development with:
```json
{
  "apiUrl": "https://localhost:5000/api"
}
```

The app automatically tries to load `config.local.json` first, then falls back to `config.json`.

## CI/CD Pipeline Configuration

### Azure DevOps Release Pipeline (Built-in JSON Variable Substitution)

Azure DevOps has **built-in support** for JSON file transformation, exactly like appSettings.json.

**Classic Release Pipeline:**

1. In your release pipeline, go to the deployment stage
2. Click on the task phase (e.g., "Run on agent")
3. Enable **"File transforms & variable substitution options"**
4. In **"JSON variable substitution"**, enter: `**/config.json`
5. Define your release variables:
   - Variable name: `apiUrl`
   - Value: `https://your-api-url.com/api`

**YAML Pipeline:**

```yaml
- task: FileTransform@1
  displayName: 'Transform config.json'
  inputs:
    folderPath: '$(System.DefaultWorkingDirectory)'
    fileType: 'json'
    targetFiles: '**/config.json'

# Or use the deployment task with automatic substitution
- task: AzureWebApp@1
  inputs:
    # ... other inputs
    enableXmlTransform: true
    JSONFiles: '**/config.json'
```

**Define Pipeline Variables:**
- Variable name: `apiUrl` (must match JSON key exactly)
- Value: Your API URL

Azure DevOps will automatically find the `apiUrl` key in `config.json` and replace its value.

```yaml
- task: Bash@3
  displayName: 'Substitute Environment Variables'
  inputs:
    targetType: 'inline'
    script: |
      envsubst < .env > .env.tmp && mv .env.tmp .env
  env:
    API_URL: $(API_URL)
```

### GitHub Actions

```yaml
- name: Substitute environment variables
  run: |
    envsubst < .env > .env.tmp && mv .env.tmp .env
  env:
    API_URL: ${{ secrets.API_URL }}
```

### Example: GitLab CI

```yaml
before_script:
  - envsubst < .env > .env.tmp && mv .env.tmp .env
```

### Manual Substitution (PowerShell)

```powershell
$env:API_URL = "https://api.example.com/api"
(Get-Content .env) -replace '\$\{API_URL\}', $env:API_URL | Set-Content .env
```

### Manual Substitution (Bash)

```bash
export API_URL="https://api.example.com/api"
envsubst < .env > .env.tmp && mv .env.tmp .env
```

## Environment Variables

### `NEXT_PUBLIC_API_URL`

The base URL for the Products API.

- **Development**: Typically `https://localhost:5000/api` or your dev server
- **Production**: Your production API endpoint

## Usage in Code

The `ProductsService` automatically reads from `process.env.NEXT_PUBLIC_API_URL`:

```typescript
import { productsService } from '@/services/ProductsService';

const products = await productsService.getProducts();
```
