using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.Common;
using Logix.Application.Resources;

namespace Logix.Application.Localization
{
    public static class BranchCodeKeys
    {
            public static ResourceKey BranchKey(string key)
            {
                return new(typeof(CommonResources), $"{key}");
            }
            public static ResourceKey NO_DATA_FOUND = BranchKey("NoDataFound");
            public static ResourceKey RECORDS_RETRIEVED = BranchKey("RecordsRetrieved");
            public static ResourceKey NO_DATA_FOUND_WITH_ID = BranchKey("NoDataWithId");
            public static ResourceKey SUCCCESS = BranchKey("Success");
            public static ResourceKey SUCCCESS_UPDATE = BranchKey("SuccessUpdate");
            public static ResourceKey WORNG = BranchKey("Worng");
        }

    
}
