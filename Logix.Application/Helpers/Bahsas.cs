using System.Globalization;
using Logix.Application.Common;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.Helpers
{
    public static class Bahsas
    {
        private const int startGreg = 1900;
        private const int endGreg = 2100;
        private static readonly string[] allFormats = { "yyyy/MM/dd", "yyyy/M/d", "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy",
        "yyyy-MM-dd", "yyyy-M-d", "dd-MM-yyyy", "d-M-yyyy", "dd-M-yyyy", "d-MM-yyyy",
        "yyyy MM dd", "yyyy M d", "dd MM yyyy", "d M yyyy", "dd M yyyy", "d MM yyyy" };

        public static string HDateNow3(HttpContext context, ISessionHelper session)
        {
            try
            {
                return context.Session.GetString("CalendarType") != null
                    ? context.Session.GetString("CalendarType") == "2"
                        ? DateTime.Now.ToString("yyyy/MM/dd", GetEnCul().DateTimeFormat)
                        : DateTime.Now.ToString("yyyy/MM/dd", GetArCul().DateTimeFormat)
                    : DateTime.Now.ToString("yyyy/MM/dd", GetArCul().DateTimeFormat);
            }
            catch (Exception)
            {
                // Handle the exception appropriately
                return "";
            }
        }

        public static bool IsHijri(string hijri, ISessionHelper session)
        {
            if (string.IsNullOrEmpty(hijri))
            {
                return false;
            }

            try
            {
                DateTime tempDate = session.CalendarType == "1"
                    ? DateTime.ParseExact(hijri, allFormats, GetArCul().DateTimeFormat, DateTimeStyles.AllowWhiteSpaces)
                    : DateTime.ParseExact(hijri, allFormats, GetEnCul().DateTimeFormat, DateTimeStyles.AllowWhiteSpaces);
                return tempDate.Year is >= startGreg and <= endGreg;
            }
            catch (Exception)
            {
                return false;
            }
        }



        private static CultureInfo GetArCul()
        {
            return new CultureInfo("en-US");
        }

        private static CultureInfo GetEnCul()
        {
            return new CultureInfo("ar-SA");
        }
    }
}
