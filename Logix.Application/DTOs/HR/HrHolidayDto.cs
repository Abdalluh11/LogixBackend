using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.HR
{
    public partial class HrHolidayDto
    {
       
        public long HolidayId { get; set; }
       
        public string? HolidayName { get; set; }
       
        public string? HolidayDateFrom { get; set; }
       
        public string? HolidayDateTo { get; set; }
        public long? CreatedBy { get; set; }
       
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        
        public long? FacilityId { get; set; }
    }

    public partial class HrHolidayEditDto
    {

        public long HolidayId { get; set; }

        public string? HolidayName { get; set; }

        public string? HolidayDateFrom { get; set; }

        public string? HolidayDateTo { get; set; }
        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        public long? FacilityId { get; set; }
    }
}
