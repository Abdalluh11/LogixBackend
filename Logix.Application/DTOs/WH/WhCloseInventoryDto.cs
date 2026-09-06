using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.WH
{
    public class WhCloseInventoryDto
    {
        public long Id { get; set; }
        public long? CurFinYear { get; set; }
        public long? NewFinYear { get; set; }
        public long? FacilityId { get; set; }
        public string? CloseDate { get; set; }
        public string? OpenDate { get; set; }
    }

    public class WhCloseInventoryEditDto
    {
        public long Id { get; set; }
        public long? CurFinYear { get; set; }
        public long? NewFinYear { get; set; }
        public long? FacilityId { get; set; }
        public string? CloseDate { get; set; }
        public string? OpenDate { get; set; }
    }
    }
