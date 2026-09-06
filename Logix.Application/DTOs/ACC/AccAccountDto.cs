using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.ACC
{
    public class AccAccountFilterDto
    {
        public string? Code { get; set; }
        public string? Code2 { get; set; }

        [StringLength(50)]
        public string? AccAccountCode { get; set; }
        [StringLength(255)]
        public string? AccAccountName { get; set; }
        [CustomDisplay("ParentAccount", "Acc")]
        public long? AccAccountParentId { get; set; }
        [CustomDisplay("Acc_Status", "Acc")]
        public bool? IsActive { get; set; }
        [CustomDisplay("AccGroup", "Acc")]
        public long? AccGroupId { get; set; }
        [CustomDisplay("Acc_ParentNo", "Acc")]

        [StringLength(50)]
        public string? AccAccountParentCode { get; set; }

        [CustomDisplay("Acc_ParentName", "Acc")]
        [StringLength(250)]
        public string? AccAccountnameParent { get; set; }
        [CustomDisplay("AccountLevel", "Acc")]

        public int? AccountLevel { get; set; }

    }
    public class AccAccountAddDto
    {

        //public long AccAccountId { get; set; }
        [CustomDisplay("Acc_No", "Acc")]

        [StringLength(50)]
        public string? AccAccountCode { get; set; }
        [CustomRequired]
        [CustomDisplay("AccNameAr", "Acc")]

        [StringLength(255)]
        public string? AccAccountName { get; set; }

        [StringLength(255)]
        [CustomDisplay("AccNameEn", "Acc")]
        public string? AccAccountName2 { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("AccGroup", "Acc")]
        public long? AccGroupId { get; set; }


        [CustomDisplay("ParentAccount", "Acc")]
        public long? AccAccountParentId { get; set; }
        ///// <summary>
        ///// مركز التكلفة الافتراضي
        [RequiredDDL(0)]
        [CustomDisplay("CostCenter", "Acc")]
        public long? CcId { get; set; }



        [RequiredDDL(0)]
        [CustomDisplay("Acc_Closing", "Acc")]
        public int? AccountCloseTypeId { get; set; }
        [CustomRequired]
        [CustomDisplay("AccountLevel", "Acc")]

        public int? AccountLevel { get; set; }



       
        [CustomDisplay("Acc_Status", "Acc")]
        public bool? IsActive { get; set; }


        [RequiredDDL(0)]
        [CustomDisplay("Currency", "Acc")]
        public int? CurrencyId { get; set; }



    }
    public class AccAccountDto
    {

        public long AccAccountId { get; set; }
        [CustomRequired]
        [CustomDisplay("AccNameAr", "Acc")]

        [StringLength(255)]
        public string? AccAccountName { get; set; }

        [StringLength(255)]
        [CustomDisplay("AccNameEn", "Acc")]
        public string? AccAccountName2 { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("AccGroup", "Acc")]
        public long? AccGroupId { get; set; }
        //[CustomRequired]
        [CustomDisplay("Acc_No", "Acc")]

        [StringLength(50)]
        public string? AccAccountCode { get; set; }
        [CustomDisplay("IsSub", "Acc")]
        public bool IsSub { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("ParentAccount", "Acc")]
        public long? AccAccountParentId { get; set; }
        /// <summary>
        /// مركز التكلفة الافتراضي
        [RequiredDDL(0)]
        [CustomDisplay("CostCenter", "Acc")]
        public long? CcId { get; set; }

        public int? CreatedBy { get; set; }

        public int? ModifiedBy { get; set; }

        public int? DeleteUserId { get; set; }

        public DateTime? CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public DateTime? DeleteDate { get; set; }
        public bool? IsDeleted { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Acc_Closing", "Acc")]
        public int? AccountCloseTypeId { get; set; }
        //[CustomRequired]
        [CustomDisplay("AccountLevel", "Acc")]

        public int? AccountLevel { get; set; }
        [CustomDisplay("Is_Help_Account", "Acc")]
        public bool IsHelpAccount { get; set; }

        public bool? Aggregate { get; set; }
        [CustomDisplay("Acc_Status", "Acc")]
        public bool? IsActive { get; set; }

        public long? FacilityId { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Currency", "Acc")]
        public int? CurrencyId { get; set; }

        public int? BranchId { get; set; }

        public long? AccAccountParentId2 { get; set; }

        public long? AccAccountParentId3 { get; set; }
        //[CustomRequired]
        [CustomDisplay("Acc_ParentNo", "Acc")]

        [StringLength(50)]
        public string? AccAccountParentCode { get; set; }
        //[CustomRequired]
        [CustomDisplay("Acc_ParentName", "Acc")]
        [StringLength(250)]
        public string? AccAccountnameParent { get; set; }
        [CustomDisplay("Note", "Acc")]

        public string? Note { get; set; }
        public bool Numbring { get; set; }
     

        [CustomDisplay("Entity", "PM")]
        public int? AccAccountType { get; set; }
     

        [CustomDisplay("DeptSec", "Hr")]
        public int? DeptID { get; set; }
        public string? Code { get; set; }
        public string? Code2 { get; set; }

        public List<AccAccountDto>? Children { get; set; }
        public string? CostCenterCode { get; set; }
        public string? CostCenterName { get; set; }
        public string? CurrencyName { get; set; }
    }

    public class AccAccountEditDto 
    {
        public long AccAccountId { get; set; }
        [CustomRequired]
        [CustomDisplay("AccNameAr", "Acc")]

        [StringLength(255)]
        public string? AccAccountName { get; set; }

        [StringLength(255)]
        [CustomDisplay("AccNameEn", "Acc")]
        public string? AccAccountName2 { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("AccGroup", "Acc")]
        public long? AccGroupId { get; set; }
        [CustomRequired]
        [CustomDisplay("Acc_No", "Acc")]

        [StringLength(50)]
        public string? AccAccountCode { get; set; }
        [CustomDisplay("IsSub", "Acc")]
        public bool IsSub { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("ParentAccount", "Acc")]
        public long? AccAccountParentId { get; set; }
        /// <summary>
        /// مركز التكلفة الافتراضي
        [RequiredDDL(0)]
        [CustomDisplay("CostCenter", "Acc")]
        public long? CcId { get; set; }



        public int? ModifiedBy { get; set; }

    


        public DateTime? ModifiedOn { get; set; }



        //[RequiredDDL(0)]
        [CustomDisplay("Acc_Closing", "Acc")]
        public int? AccountCloseTypeId { get; set; }
        [CustomRequired]
        [CustomDisplay("AccountLevel", "Acc")]

        public int? AccountLevel { get; set; }
        [CustomDisplay("Is_Help_Account", "Acc")]
        public bool IsHelpAccount { get; set; }

        public bool? Aggregate { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Acc_Status", "Acc")]
        public bool? IsActive { get; set; }

        public long? FacilityId { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Currency", "Acc")]
        public int? CurrencyId { get; set; }

        public int? BranchId { get; set; }

        public long? AccAccountParentId2 { get; set; }

        public long? AccAccountParentId3 { get; set; }
        //[CustomRequired]
        [CustomDisplay("Acc_ParentNo", "Acc")]

        [StringLength(50)]
        public string? AccAccountParentCode { get; set; }
        //[CustomRequired]
        [CustomDisplay("Acc_ParentName", "Acc")]
        [StringLength(250)]
        public string? AccAccountnameParent { get; set; }
        [CustomDisplay("Note", "Acc")]

        public string? Note { get; set; }
        public bool Numbring { get; set; }
    }

}
  


