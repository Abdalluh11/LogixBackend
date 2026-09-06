using Logix.Application.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.Main
{
    public class SysUserTrackingDto
    {
        public long Id { get; set; }

        [CustomDisplay("ScreenPath", "Main")]
        public string? Url { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        [Column("User_ID")]
        [CustomDisplay("User", "Main")]
        public int? UserId { get; set; }
        [Column("Emp_ID")]
        [CustomDisplay("EmpID", "Hr")]
        public int? EmpId { get; set; }
    }
}
