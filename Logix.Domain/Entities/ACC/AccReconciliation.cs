using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.ACC
{
    [Table("ACC_Reconciliation")]
    public partial class AccReconciliation
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        public long? Code { get; set; }
        [Column("R_Date")]
        [StringLength(10)]
        public string? RDate { get; set; }
        [Column("Last_R_Date")]
        [StringLength(10)]
        public string? LastRDate { get; set; }
        [Column("Bank_ID")]
        public long? BankId { get; set; }
        [Column("Account_ID")]
        public long? AccountId { get; set; }
        [StringLength(10)]
        public string? StatementDate { get; set; }
        [Column("Beginning_Balance", TypeName = "decimal(18, 2)")]
        public decimal? BeginningBalance { get; set; }
        [Column("Ending_Balance", TypeName = "decimal(18, 2)")]
        public decimal? EndingBalance { get; set; }
        [Column("Total_Credit", TypeName = "decimal(18, 2)")]
        public decimal? TotalCredit { get; set; }
        [Column("Total_Debit", TypeName = "decimal(18, 2)")]
        public decimal? TotalDebit { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Bank_Balance", TypeName = "decimal(18, 2)")]
        public decimal? BankBalance { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Remaining { get; set; }
        [Column("Account_Balance", TypeName = "decimal(18, 2)")]
        public decimal? AccountBalance { get; set; }
    }
}
