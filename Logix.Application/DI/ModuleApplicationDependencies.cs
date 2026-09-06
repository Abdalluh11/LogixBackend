using System.Reflection;
using Logix.Application.Helpers;
using Logix.Application.Helpers.Acc;
using Microsoft.Extensions.DependencyInjection;

namespace Logix.Application.DI
{
    public static class ModuleApplicationDependencies
    {

        public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
        {
            // is written in MainModule.cs
            //_ = services.AddTransient<ISessionHelper, SessionHelper>();   

            _ = services.AddTransient<IGetAccountIDByCodeHelper, GetAccountIDByCodeHelper>();
            _ = services.AddTransient<IGetRefranceByCodeHelper, GetRefranceByCodeHelper>();
            _ = services.AddTransient<IGetAccJournaCodeHelper, GetAccJournaCodeHelper>();
            _ = services.AddTransient<ISysConfigurationAppHelper, SysConfigurationAppHelper>();
            _ = services.AddTransient<IEmailAppHelper, EmailAppHelper>();

            #region Add By Abdullah
            // AutoMapper
            _ = services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());
            //// FluentValidation
            //services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // MediatR Validation Pipeline
            //services.AddTransient(
            //    typeof(IPipelineBehavior<,>),
            //    typeof(ValidationBehavior<,>));

            // MediatR
            _ = services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssemblies(
                    Assembly.GetExecutingAssembly()));

            #endregion
            return services;

        }
    }
}
