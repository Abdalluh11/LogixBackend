using Logix.Application.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.Main
{
    public class SysCustomerGroupFilterDto
    {
        public int? CusTypeId { get; set; }
        public string? Name { get; set; }
    }

    public class SysCustomerGroupDto
    {
        public int Id { get; set; }
        [CustomRequired]
        [StringLength(50)]
        [CustomDisplay("Category", "Main")]
        public string? Name { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("CategoryType", "Main")]
        public int? CusTypeId { get; set; }
        //public long? CreatedBy { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public long? ModifiedBy { get; set; }
        //public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;

        public long? ParentId { get; set; }

        public int? FacilityId { get; set; }
        [StringLength(50)]
        public string? Code { get; set; }

        //for display
        public string? CusTypeName { get; set; }
    }

    public class SysCustomerGroupEditDto
    {
        public int Id { get; set; }
        [CustomRequired]
        [StringLength(50)]
        [CustomDisplay("Category", "Main")]
        public string? Name { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("CategoryType", "Main")]
        public int? CusTypeId { get; set; }

        //public long? ModifiedBy { get; set; }

        //public DateTime? ModifiedOn { get; set; }
        //public int? FacilityId { get; set; }

        public long? ParentId { get; set; }

        [StringLength(50)]
        public string? Code { get; set; }
    }
}
