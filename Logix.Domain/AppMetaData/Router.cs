namespace Logix.Domain.AppMetaData
{
    public static class Router
    {
        public const string SingleRoute = "{id}";
        //  Api/v1
        public const string root = "api";
        public const string version = "v1";
        public const string Rule = root + "/" + version + "/";
        //public const string Rule = "/";

        public static class WH
        {
            public const string WhPrefix = Rule + "WH";

            public static class UnitMeasureRoute
            {
                public const string UnitMeasurePrefix = WhPrefix + "/UnitMeasure";
                public const string Create = UnitMeasurePrefix + "/Create";
                public const string Edit = UnitMeasurePrefix + "/Edit";
                public const string Delete = UnitMeasurePrefix + "/Delete/{id}";
                public const string Pagination = UnitMeasurePrefix + "/Pagination";
                public const string GetUnitById = UnitMeasurePrefix + "/Unit-By-Id/{id}";
                public const string AllUnits = UnitMeasurePrefix + "/GetAllUnits";
            }


            public static class InventoryRoute
            {
                public const string Prefix = WhPrefix + "/Inventory";
                public const string Create = Prefix + "/Create";
                public const string Edit = Prefix + "/Edit";
                public const string Delete = Prefix + "/Delete/{id}";
                public const string Pagination = Prefix + "/Pagination";
                public const string GetInventoryById = Prefix + "/Inventory-By-Id/{id}";
                public const string AllInventories = Prefix + "/GetAllInventories";
                //
                public const string GetInvSectionById = Prefix + "/InvSection-By-Id/{id}";

                public const string AllInvSection = Prefix + "/GetAllInvSection";
            }








        }



    }
}
