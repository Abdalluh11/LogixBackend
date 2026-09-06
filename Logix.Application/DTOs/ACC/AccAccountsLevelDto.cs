using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.ACC
{
    public class AccAccountsLevelDto
    {
       
        public long LevelId { get; set; }
        public int? NoOfDigit { get; set; }
    }
    public class AccAccountsLevelEditDto
    {

        public long LevelId { get; set; }
        public int? NoOfDigit { get; set; }
    }
}
