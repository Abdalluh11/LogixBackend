using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Domain.ACC
{
    [Table("Acc_Accounts_Level")]
    public partial class AccAccountsLevel
    {
        [Key]
        [Column("Level_ID")]
        public long LevelId { get; set; }
        public int? NoOfDigit { get; set; }
    }
}
