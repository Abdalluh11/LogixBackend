using System;
using System.Collections.Generic;

namespace Logix.Domain.WH
{
    public partial class WhInventorySectionsEmpVw
    {
        public long Id { get; set; }
        public long? SectionsId { get; set; }
        public long? EmpId { get; set; }
        public bool? IsDeleted { get; set; }
        public string? EmpCode { get; set; }
        public string? EmpName { get; set; }
    }
}
