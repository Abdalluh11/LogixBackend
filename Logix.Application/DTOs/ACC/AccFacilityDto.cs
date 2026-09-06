using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.ACC
{
    public class AccFacilityDto
    {
        public long FacilityId { get; set; }
        public string? FacilityName { get; set; }
        public string? FacilityName2 { get; set; }
        public string? FacilityLogo { get; set; }
        public string? FacilityPhone { get; set; }
        public string? FacilityMobile { get; set; }
        public string? FacilityEmail { get; set; }
        public string? FacilitySite { get; set; }
        public string? FacilityAddress { get; set; }
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public int? DeleteUserId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public DateTime? DeleteDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string? BillHeader { get; set; }
        public string? BillFooter { get; set; }
        public long? AccountCash { get; set; }
        public long? AccountChequ { get; set; }
        public long? AccountCustomer { get; set; }
        public long? AccountInvestor { get; set; }
        public long? AccountSupplier { get; set; }
        public long? AccountChequUnderCollection { get; set; }
        public long? AccountCostSales { get; set; }
        public long? AccountSalesProfits { get; set; }
        public long? AccountInstallmentsUnderCollection { get; set; }
        public long? AccountInvestorProfits { get; set; }
        public long? AccountSales { get; set; }
        public long? AccountFeeManage { get; set; }
        public long? AccountProfitInstallment { get; set; }
        public long? AccountProfitInstallmentDeferred { get; set; }
        public long? AccountMerchandiseInventory { get; set; }
        public long? AccountCostGoodsSold { get; set; }
        public long? AccountCashSales { get; set; }
        public long? AccountReceivablesSales { get; set; }
        public long? AccountInventoryTransit { get; set; }
        public long? AccountBranches { get; set; }
        public long? GroupIncame { get; set; }
        public long? GroupExpenses { get; set; }
        public long? GroupAssets { get; set; }
        public long? GroupLiabilities { get; set; }
        public long? GroupCopyrights { get; set; }
        public long? AccountContractors { get; set; }
        public int? LnkInoviceInventory { get; set; }
        public int? LnkBillInventroy { get; set; }
        public long? CcIdProjects { get; set; }
        public long? DiscountAccountId { get; set; }
        public long? DiscountCreditAccountId { get; set; }
        public string? LogoPrint { get; set; }
        public string? HeaderName { get; set; }
        public string? ImgFooter { get; set; }
        public string? IdNumber { get; set; }
        public string? NoLabourOfficeFile { get; set; }
        public string? CommissionerName { get; set; }
        public int? Posting { get; set; }
        public int? LnkReInoviceInventory { get; set; }
        public int? LnkReBillInventroy { get; set; }
        public long? CcIdItems { get; set; }
        public int? LnkTransfersInventory { get; set; }
        public string? Stamp { get; set; }
        public int? SalesAccountType { get; set; }
        public bool? SeparateAccountCustomer { get; set; }
        public bool? SeparateAccountSupplier { get; set; }
        public long? ProfitAndLossAccountId { get; set; }
        public bool? UsingPurchaseAccount { get; set; }
        public long? PurchaseAccountId { get; set; }
        public bool? VatEnable { get; set; }
        public long? SalesVatAccountId { get; set; }
        public long? PurchasesVatAccountId { get; set; }
        public string? VatNumber { get; set; }
        public long? AccountDeferredIncome { get; set; }
        public bool? SeparateAccountContractor { get; set; }
        public long? AccountMembers { get; set; }

        public int? IdentitiType { get; set; }

        [StringLength(50)]
        public string? PostalCode { get; set; }

        [StringLength(50)]
        public string? RegionName { get; set; }

        [StringLength(100)]
        public string? StreetName { get; set; }

        [StringLength(100)]
        public string? DistrictName { get; set; }

        [StringLength(50)]
        public string? BuildingNumber { get; set; }
        [StringLength(50)]
        public string? CountryCode { get; set; }
        [StringLength(50)]
        public string? AdditionalStreetAddress { get; set; }
    }

    public class AccFacilityFilterDto
    {
        public string? FacilityName { get; set; }
        public string? IdNumber { get; set; }
        public string? NoLabourOfficeFile { get; set; }
        public string? FacilityPhone { get; set; }
        public string? FacilityEmail { get; set; }
        public string? CommissionerName { get; set; }
        public string? FacilityAddress { get; set; }
    }

    public class AccFacilityEditDto
    {
        public long FacilityId { get; set; }
        [CustomRequired]
        [CustomDisplay("CompanyArName", "Main")]
        public string? FacilityName { get; set; }
        [CustomRequired]
        [CustomDisplay("CompanyEnName", "Main")]
        public string? FacilityName2 { get; set; }
        [CustomRequired]
        [CustomDisplay("CommissionerName", "Main")]
        public string? CommissionerName { get; set; }
        [CustomRequired]
        [CustomDisplay("mobile", "Common")]
        public string? FacilityMobile { get; set; }
        [CustomRequired]
        [CustomDisplay("phone", "Common")]
        public string? FacilityPhone { get; set; }
        [CustomRequired]
        [CustomDisplay("website", "Common")]
        public string? FacilitySite { get; set; }
        [CustomRequired]
        [CustomDisplay("email", "Common")]
        public string? FacilityEmail { get; set; }
        [CustomRequired]
        [CustomDisplay("identifier", "Common")]
        public string? IdNumber { get; set; }
        [CustomRequired]
        [CustomDisplay("LaborOfficeFileNumber", "Main")]
        public string? NoLabourOfficeFile { get; set; }
        public string? VatNumber { get; set; }
        [CustomRequired]
        [CustomDisplay("address", "Common")]
        public string? FacilityAddress { get; set; }

        public int? IdentitiType { get; set; }
        [StringLength(50)]
        public string? RegionName { get; set; }
        [StringLength(100)]
        public string? StreetName { get; set; }
        [StringLength(100)]
        public string? DistrictName { get; set; }
        
        [StringLength(50)]
        public string? BuildingNumber { get; set; }
        [StringLength(50)]
        public string? PostalCode { get; set; }
        [StringLength(50)]
        public string? CountryCode { get; set; }
        [StringLength(50)]
        public string? AdditionalStreetAddress { get; set; }

        //public IFormFile? FileUploaded { get; set; }
        //public string? Stamp { get; set; }
    }
    
    public class AccFacilityEditProfileDto
    {
        public long FacilityId { get; set; }
        [CustomRequired]
        [CustomDisplay("CompanyArName", "Main")]
        public string? FacilityName { get; set; }
        [CustomRequired]
        [CustomDisplay("CompanyEnName", "Main")]
        public string? FacilityName2 { get; set; }
        [CustomRequired]
        [CustomDisplay("CommissionerName", "Main")]
        public string? CommissionerName { get; set; }
        [CustomRequired]
        [CustomDisplay("mobile", "Common")]
        public string? FacilityMobile { get; set; }
        [CustomRequired]
        [CustomDisplay("phone", "Common")]
        public string? FacilityPhone { get; set; }
        [CustomRequired]
        [CustomDisplay("website", "Common")]
        public string? FacilitySite { get; set; }
        [CustomRequired]
        [CustomDisplay("email", "Common")]
        public string? FacilityEmail { get; set; }
        [CustomRequired]
        [CustomDisplay("identifier", "Common")]
        public string? IdNumber { get; set; }
        [CustomRequired]
        [CustomDisplay("LaborOfficeFileNumber", "Main")]
        public string? NoLabourOfficeFile { get; set; }
        public string? VatNumber { get; set; }
        public int? IdentitiType { get; set; }

        [CustomRequired]
        [CustomDisplay("address", "Common")]
        public string? FacilityAddress { get; set; }

        //public IFormFile? FacilityLogoUploaded { get; set; }
        public string? FacilityLogo { get; set; }

        //public IFormFile? LogoPrintUploaded { get; set; }
        public string? LogoPrint { get; set; }

        //public IFormFile? ImgFooterUploaded { get; set; }
        public string? ImgFooter { get; set; }

        //public IFormFile? StampUploaded { get; set; }
        //public string? Stamp { get; set; }
    }

    public class AccFacilityProfileDto
    {
        public long FacilityId { get; set; }
        [CustomRequired]
        [CustomDisplay("CompanyArName", "Main")]
        public string? FacilityName { get; set; }
        [CustomRequired]
        [CustomDisplay("CompanyEnName", "Main")]
        public string? FacilityName2 { get; set; }
        [CustomRequired]
        [CustomDisplay("CommissionerName", "Main")]
        public string? CommissionerName { get; set; }
        [CustomRequired]
        [CustomDisplay("mobile", "Common")]
        public string? FacilityMobile { get; set; }
        [CustomRequired]
        [CustomDisplay("phone", "Common")]
        public string? FacilityPhone { get; set; }
        [CustomRequired]
        [CustomDisplay("website", "Common")]
        public string? FacilitySite { get; set; }
        [CustomRequired]
        [CustomDisplay("email", "Common")]
        public string? FacilityEmail { get; set; }
        [CustomRequired]
        [CustomDisplay("identifier", "Common")]
        public string? IdNumber { get; set; }

        [CustomRequired]
        [CustomDisplay("address", "Common")]
        public string? FacilityAddress { get; set; }

        public string? FacilityLogo { get; set; }
    }

}
