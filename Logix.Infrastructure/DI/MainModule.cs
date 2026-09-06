using Autofac;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Localization;
using Logix.Infrastructure.Repositories;
namespace Logix.Infrastructure.DI
{
    public class MainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        { 
            // Repositories
             builder.RegisterGeneric(typeof(QueryRepository<>))
                .As(typeof(IQueryRepository<>));


             builder.RegisterType<UnitOfWork>()
                .As<IUnitOfWork>();

            // Localization
             builder.RegisterType<LocalizationService>()
                .As<ILocalizationService>()
                .InstancePerLifetimeScope();

            // Assembly registrations
           builder.RegisterAssemblyTypes(
                    AppDomain.CurrentDomain.Load("Logix.Infrastructure"))
                .Where(t =>
                    t.Name.EndsWith("Repository") ||
                    t.Name.EndsWith("Manager"))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();
        }
    }
}
