using Logix.Application.Validators;

namespace Logix.Application.DTOs.ACC
{
    public class AccCostCenterFilterDto
    {
        [CustomDisplay("Cc_No", "Acc")]
        public string? CostCenterCode { get; set; }
        [CustomDisplay("Cc_Name", "Acc")]
        public string? CostCenterName { get; set; }
        [CustomDisplay("CC_Parent", "Acc")]
        public string? CostCenterCodeParent { get; set; }
        [CustomDisplay("cc_ParentName", "Acc")]
        public string? CostCenterNameParent { get; set; }

    }
    public class AccCostCenterDto
    {


        public long CcId { get; set; }
        [CustomDisplay("Company", "Acc")]
        public long? FacilityId { get; set; }

        public long? FinYear { get; set; }

        public long? PeriodId { get; set; }

        [CustomDisplay("Cc_No", "Acc")]
        public string? CostCenterCode { get; set; }
        [CustomRequired("CostCenterNameValidation")]
        [CustomDisplay("Cc_Name", "Acc")]
        public string? CostCenterName { get; set; }
        [CustomRequired("Cc_NameEn")]
        [CustomDisplay("Cc_NameEn", "Acc")]
        public string? CostCenterName2 { get; set; }

        [CustomDisplay("CC_Parent", "Acc")]
        public long? CcParentId { get; set; }

        public int? CreatedBy { get; set; }


        public DateTime? CreatedOn { get; set; }

        public bool? IsDeleted { get; set; }

        public int? CostCenterLevel { get; set; }
        [CustomDisplay("IsSub", "Acc")]
        public bool? IsParent { get; set; } = false;
        public bool? IsActive { get; set; }
        [CustomDisplay("CC_Parent", "Acc")]
        public string? CostCenterCodeParent { get; set; }

        public string? CostCenterCode2 { get; set; }
        [CustomDisplay("FromNo", "Common")]
        public string? Code { get; set; }
        [CustomDisplay("ToNo", "Common")]
        public string? Code2 { get; set; }
        [CustomDisplay("cc_ParentName", "Acc")]
        public string? CostCenterNameParent { get; set; }

        public List<AccCostCenterDto>? Children { get; set; }
        public string? Note { get; set; }
        public bool Numbring { get; set; }
    }
    public class AccCostCenterEditDto
    {
        public long CcId { get; set; }
        [CustomRequired("CompanyNoValidation")]
        [CustomDisplay("Company", "Acc")]
        public long? FacilityId { get; set; }

        public long? FinYear { get; set; }

        public long? PeriodId { get; set; }
        [CustomDisplay("Cc_No", "Acc")]
        public string? CostCenterCode { get; set; }
        [CustomRequired("CostCenterNameValidation")]
        [CustomDisplay("Cc_Name", "Acc")]
        public string? CostCenterName { get; set; }
        [CustomRequired("Cc_NameEn")]
        [CustomDisplay("Cc_NameEn", "Acc")]
        public string? CostCenterName2 { get; set; }
        [CustomDisplay("CC_Parent", "Acc")]
        public long? CcParentId { get; set; }
        public int? CostCenterLevel { get; set; }
        [CustomDisplay("IsSub", "Acc")]
        public bool? IsParent { get; set; }
        //public bool? IsActive { get; set; }

        public string? CostCenterCodeParent { get; set; }

        public string? CostCenterCode2 { get; set; }
        public string? Note { get; set; }
    }
}
