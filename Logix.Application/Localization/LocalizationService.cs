using System.Globalization;
using Logix.Application.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;
namespace Logix.Application.Localization
{

    public class LocalizationService : ILocalizationService
    {
        private readonly IStringLocalizerFactory _factory;
        

        public LocalizationService(IStringLocalizerFactory factory)
        {
            _factory = factory;
        }

        public IList<CultureInfo> GetSupportedCultures()
        {
            return new List<CultureInfo>
            {
                // we can add any language code here for other languages
                new CultureInfo("ar-SA"),
                new CultureInfo("en-US")
            };
        }

        public void ConfigureLocalization(IApplicationBuilder app)
        {
            var supportedCultures = GetSupportedCultures();

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                //DefaultRequestCulture = new RequestCulture("en-US"),
                DefaultRequestCulture = new RequestCulture("ar-SA"),

                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures,


            });
            Console.WriteLine($"=========in infra, current culture: {CultureInfo.CurrentUICulture}");
        }

        public string Get(
            ResourceKey resourceKey,
            params object[] arguments)
        {
            IStringLocalizer localizer = _factory.Create(resourceKey.ResourceType);

            return localizer[resourceKey.Key, arguments];
        }

        public string Get(string resourceKey, string key, params object[] arguments)
        {
            string resource = resourceKey;
            IStringLocalizer localizer = _factory.Create(resource,"Logix.Application");
            return localizer[key, arguments];
        }


    }
}