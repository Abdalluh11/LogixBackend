

using Logix.Application.Common;
using Logix.Application.Resources;

namespace Logix.Application.Localization
{
    public static partial class CommonResourcesKeys
    {
        public static ResourceKey CommonKey(string key)
        {
            return new(typeof(CommonResources), $"{key}");
        }
        public static ResourceKey NO_DATA_FOUND = CommonKey("NoDataFound");

        public static ResourceKey RECORDS_RETRIEVED = CommonKey("RecordsRetrieved");

        public static ResourceKey NO_DATA_FOUND_WITH_ID = CommonKey("NoDataWithId");

        public static ResourceKey SUCCCESS = CommonKey("Success");

        public static ResourceKey SUCCCESS_UPDATE = CommonKey("SuccessUpdate"); 
        public static ResourceKey WORNG = CommonKey("Worng");
    }
}
