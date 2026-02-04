using AI.RulesEngine.Managers.Implementation;
using AI.RulesEngine.Managers.Interfaces;
using AI.RulesEngine.Repositories.Implementation;
using AI.RulesEngine.Repositories.Interfaces;
using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AI.RulesEngine.DependencyResolution
{
    public class DependencyRegistrar : Autofac.Module
    {
        private readonly IConfiguration _configuration;

        public DependencyRegistrar(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        protected override void Load(ContainerBuilder builder)
        {
            try
            {
                // Get Key Vault URI and container name from configuration
                var keyVaultUri = _configuration["KeyVault:Uri"] ?? "https://ai-rulesengine-kv-dev.vault.azure.net/";
                var containerName = _configuration["Storage:ContainerName"] ?? "products";

                // Register repositories with constructor parameters
                builder.Register(c => new StorageRepository(keyVaultUri, containerName))
                    .As<IStorageRepository>()
                    .InstancePerLifetimeScope();

                builder.RegisterType<StorageManager>().As<IStorageManager>().InstancePerLifetimeScope();
            }
            catch (Exception ex)
            {
                // Log exception if needed
                throw;
            }
        }
    }
}
