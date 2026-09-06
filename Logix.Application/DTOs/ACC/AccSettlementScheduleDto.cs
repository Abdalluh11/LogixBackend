using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.ACC
{
    public class AccSettlementScheduleDto
    {

       
        public long Id { get; set; }
       
        public long? JId { get; set; }
        public string? Description { get; set; }
        public long CreatedBy { get; set; }
        
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
       
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        
        public int? InstallmentCnt { get; set; }
        
        public decimal? InstallmentValue { get; set; }
        
        public string? StartDate { get; set; }
        
        public string? EndDate { get; set; }
       
        public int? StatusId { get; set; }
        
        public long? FinYear { get; set; }
       
        public int? DocTypeId { get; set; }
       
        public long? FacilityId { get; set; }
        
        public long? BranchId { get; set; }
        
        public int? CurrencyId { get; set; }
        
        public decimal? ExchangeRate { get; set; }
        public long? Code { get; set; }
    }

    public class AccSettlementScheduleEditDto
    {


        public long Id { get; set; }

        public long? JId { get; set; }
        public string? Description { get; set; }
        public long CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }

        public int? InstallmentCnt { get; set; }

        public decimal? InstallmentValue { get; set; }

        public string? StartDate { get; set; }

        public string? EndDate { get; set; }

        public int? StatusId { get; set; }

        public long? FinYear { get; set; }

        public int? DocTypeId { get; set; }

        public long? FacilityId { get; set; }

        public long? BranchId { get; set; }

        public int? CurrencyId { get; set; }

        public decimal? ExchangeRate { get; set; }
        public long? Code { get; set; }
    }

}
