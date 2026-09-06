using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.WH
{
    public class WhInventoriesStatusDto
    {
        public int Id { get; set; }
        public string? StatusName { get; set; }
        public string? StatusName2 { get; set; }
    }
    public class WhInventoriesStatusEditDto
    {
        public int Id { get; set; }
        public string? StatusName { get; set; }
        public string? StatusName2 { get; set; }
    }
}
