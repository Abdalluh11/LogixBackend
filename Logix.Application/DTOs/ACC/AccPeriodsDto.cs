using Logix.Application.Validators;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.ACC
{
  public class AccPeriodsDto
    {
      
        public long PeriodId { get; set; }
      
        public string? PeriodStartDateHijri { get; set; }
        [CustomRequired("FinStartDateValidation")]
        [CustomDisplay("PeriodStart", "Acc")]
        public string? PeriodStartDateGregorian { get; set; }
  
        public string? PeriodEndDateHijri { get; set; }
        [CustomRequired("FinEndDateValidation")]
        [CustomDisplay("PeriodEnd", "Acc")]
        public string? PeriodEndDateGregorian { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Finyear", "Acc")]
        public long? FinYear { get; set; }
      
       // public int? InsertUserId { get; set; }
        public long? CreatedBy { get; set; }
    
    
      //  public DateTime InsertDate { get; set; }
        public DateTime CreatedOn { get; set; }

  
      //  public bool? FlagDelete { get; set; }
        public bool? IsDeleted { get; set; }
     
        public long? FacilityId { get; set; }
        [CustomDisplay("AccPeriodStatus", "Acc")]

        public int? PeriodState { get; set; }
    }
    public class AccPeriodsEditDto
    {
        
        public long PeriodId { get; set; }
      
        public string? PeriodStartDateHijri { get; set; }
        [CustomRequired("FinStartDateValidation")]
        [CustomDisplay("PeriodStart", "Acc")]

        public string? PeriodStartDateGregorian { get; set; }
        public string? PeriodEndDateHijri { get; set; }

        [CustomRequired("FinEndDateValidation")]
        [CustomDisplay("PeriodEnd", "Acc")]
        public string? PeriodEndDateGregorian { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("Finyear", "Acc")]
        public long? FinYear { get; set; }


        [CustomDisplay("AccPeriodStatus", "Acc")]
        public int? PeriodState { get; set; }
    }
}
