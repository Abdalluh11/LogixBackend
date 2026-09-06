using Logix.Application.Common;
using Logix.Application.Resources;
namespace Logix.Application.Localization
{
    public static class WHResourcesKeys
    {

        private static ResourceKey MyKey(string key)
        {
            return new(typeof(WHResources), $"{key}");
        }

        // Unit Measure
        public static ResourceKey INVALID_UNIT_Id = MyKey("InvalidUnitId"); 
        public static ResourceKey UNIT_NOT_FOUND = MyKey("UnitNotFound");
        public static ResourceKey UNIT_SUCCESS_DELETE = MyKey("UnitSuccessDelete");
        public static ResourceKey UNIT_SUCCESS_ADD = MyKey("UnitSuccessAdd");
        public static ResourceKey UNIT_SUCCESS_UPDATE = MyKey("UnitSuccessUpdate");

        // Inventory
        public static ResourceKey INVALID_INVENTORY_Id = MyKey("InvalidInventoryId");
        public static ResourceKey INVENTORY_NOT_FOUND = MyKey("InventoryNotFound");
        public static ResourceKey INVENTORY_SUCCESS_DELETE = MyKey("InventorySuccessDelete");
        public static ResourceKey INVENTORY_SUCCESS_ADD = MyKey("InventorySuccessAdd");
        public static ResourceKey INVENTORY_SUCCESS_UPDATE = MyKey("InventorySuccessUpdate");

        // InventorySection
        public static ResourceKey INVALID_INV_SEC_Id = MyKey("InvalidInvSecId");
        public static ResourceKey INV_SEC_NOT_FOUND = MyKey("InvSecNotFound");
        public static ResourceKey INV_SEC_SUCCESS_DELETE = MyKey("InvSecSuccessDelete");
        public static ResourceKey INV_SEC_SUCCESS_ADD = MyKey("InvSecSuccessAdd");
        public static ResourceKey INV_SEC_SUCCESS_UPDATE = MyKey("InvSecSuccessUpdate");



    }
}
