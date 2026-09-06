using System.Globalization;
using Microsoft.AspNetCore.Builder;

namespace Logix.Application.Common
{

    public interface ILocalizationService
    {
        IList<CultureInfo> GetSupportedCultures();
        void ConfigureLocalization(IApplicationBuilder app);
        string Get(
            ResourceKey resourceKey,
            params object[] arguments);
        string Get(
            string resourceKey,
            string key,
            params object[] arguments);
    }

}
