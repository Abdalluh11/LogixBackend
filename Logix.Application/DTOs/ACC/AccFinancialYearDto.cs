using Logix.Application.Validators;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;



namespace Logix.Application.DTOs.ACC
{
    public class AccFinancialYearDto
    {
        public long FinYear { get; set; }
        [CustomRequired("GregFinStartDateValidation")]
        [CustomDisplay("Finyear", "Acc")]
        public int FinYearGregorian { get; set; }

        public int? FinYearHijri { get; set; }
        public string? StartDateHijri { get; set; }

        [StringLength(50)]
        [CustomRequired("FinStartDateValidation")]
        [CustomDisplay("FinYearStartDate", "Acc")]
        public string StartDateGregorian { get; set; } = null!;

        public string? EndDateHijri { get; set; }

        [StringLength(50)]
        [CustomRequired("FinEndDateValidation")]
        [CustomDisplay("FinYearEndDate", "Acc")]
        public string EndDateGregorian { get; set; } = null!;
        public int? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }


        public bool? IsDeleted { get; set; }

        public long? FacilityId { get; set; }

        [CustomDisplay("FinYearStatus", "Acc")]
        public int? FinState { get; set; }
    }
    public class AccFinancialYearEditDto
    {

        public long FinYear { get; set; }

        [CustomRequired("GregFinStartDateValidation")]
        [CustomDisplay("Finyear", "Acc")]
        public int FinYearGregorian { get; set; }

        public int? FinYearHijri { get; set; }
        [StringLength(50)]
        public string? StartDateHijri { get; set; }

        [StringLength(50)]
        [CustomRequired("FinStartDateValidation")]
        [CustomDisplay("FinYearStartDate", "Acc")]
        public string StartDateGregorian { get; set; } = null!;

        [StringLength(50)]
        public string? EndDateHijri { get; set; }

        [StringLength(50)]
        [CustomRequired("FinEndDateValidation")]
        [CustomDisplay("FinYearEndDate", "Acc")]
        public string EndDateGregorian { get; set; } = null!;

        [CustomDisplay("FinYearStatus", "Acc")]
        public int? FinState { get; set; }
    }
}
