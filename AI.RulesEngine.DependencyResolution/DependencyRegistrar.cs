using Autofac;
using Microsoft.Extensions.Logging;

namespace AI.RulesEngine.DependencyResolution
{
    public class DependencyRegistrar : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            try
            {
                // Register repositories
                // builder.RegisterType<YourRepository>().As<IYourRepository>().InstancePerLifetimeScope();
            }
            catch (Exception ex)
            {
                // Log exception if needed
                throw;
            }
        }
    }
}
