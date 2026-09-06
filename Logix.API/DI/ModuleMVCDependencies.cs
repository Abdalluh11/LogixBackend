
using Logix.API.Helpers;
using Logix.API.Helpers.PermissionStrategies;
using Logix.API.Services.CsvService;
using Logix.API.Services.ExcelService;
using Logix.API.Services.ExportService;
using Logix.API.Services.HtmlService;
using Logix.API.Services.JsonService;
using Logix.API.Services.XmlService;
using Logix.API.Services.YamlService;

namespace Logix.API.DI
{

    public static class ModuleAPIDependencies
    {
        public static IServiceCollection AddAPIDependencies(this IServiceCollection services)
        {
            // Permission Strategy  By Abdullah Anwar
            services.AddScoped<IPermissionStrategy, AddPermissionStrategy>();
            services.AddScoped<IPermissionStrategy, EditPermissionStrategy>();
            services.AddScoped<IPermissionStrategy, DeletePermissionStrategy>();
            services.AddScoped<IPermissionStrategy, ShowPermissionStrategy>();
            services.AddScoped<IPermissionStrategy, PrintPermissionStrategy>();
            //////////

            services.AddScoped<IExportService, ExportService>();
            services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<ICsvService, CsvService>();
            services.AddScoped<IHtmlService, HtmlService>();
            services.AddScoped<IJsonService, JsonService>();
            services.AddScoped<IXmlService, XmlService>();
            services.AddScoped<IYamlService, YamlService>();
            //
            services.AddScoped<IDDListHelper, DDListHelper>();
            services.AddScoped<IApiDDLHelper, ApiDDLHelper>();
            services.AddScoped<IFilesHelper, FilesHelper>();
            services.AddTransient<IPermissionHelper, PermissionHelper>();
            services.AddTransient<ISysConfigurationHelper, SysConfigurationHelper>();
            services.AddTransient<IScreenPropertiesHelper, ScreenPropertiesHelper>();
            services.AddTransient<IEmailService, EmailService>();

            return services;
        }
    }
}
