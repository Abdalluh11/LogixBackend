using Autofac;
using Logix.Application.Common;


namespace Logix.Application.DI
{
    public class MainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            _ = builder.RegisterType<SessionHelper>().As<ISessionHelper>().InstancePerLifetimeScope();
            _ = builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.Load("Logix.Application"))
                   .Where(t => t.Name.EndsWith("Service") || t.Name.EndsWith("Manager"))
                   .AsImplementedInterfaces()
                   .InstancePerLifetimeScope();

        }
    }
}
