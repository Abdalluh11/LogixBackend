using Logix.Application.Validators;
using Logix.Domain.Base;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.Main
{
    public class SysFormFilterDto
    {
        public string? Name { get; set; }
        public long? SystemId { get; set; }
    }

    public class SysFormDto
    {
        public long? Id { get; set; }
        [CustomRequired]
        [CustomDisplay("ar_name", "Common")]
        [StringLength(50)]
        public string? Name1 { get; set; }
        
        [StringLength(50)]
        public string? Name2 { get; set; }
        
        [RequiredDDL(0)]
        [CustomDisplay("System", "Main")]
        public long? SystemId { get; set; }
        //public IFormFile? FileUploaded { get; set; }
        [StringLength(150)]
        public string? Url { get; set; }
        public bool? IsDeleted { get; set; }

        //public long? CreatedBy { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public long? ModifiedBy { get; set; }
        //public DateTime? ModifiedOn { get; set; }
    }

    public class SysFormEditDto
    {
        public long? Id { get; set; }

        [CustomRequired]
        [CustomDisplay("ar_name", "Common")]
        [StringLength(50)]
        public string? Name1 { get; set; }

        [StringLength(50)]
        public string? Name2 { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("System", "Main")]
        public long? SystemId { get; set; }
        //public IFormFile? FileUploaded { get; set; }
        [StringLength(150)]
        public string? Url { get; set; }

        //public long? ModifiedBy { get; set; }
        //public DateTime? ModifiedOn { get; set; }
    }
}
