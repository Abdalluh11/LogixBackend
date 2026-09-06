using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.ACC
{
    [Keyless]
    [Table("ACC_CertificateSettings")]
    public partial class AccCertificateSetting
    {
        [Column("ID")]
        public long Id { get; set; }
        [Column("CSR")]
        public string? Csr { get; set; }
        public string? PrivateKey { get; set; }
        public string? Secret { get; set; }
        public string? Certificate { get; set; }
        public string? UserName { get; set; }
        public DateTime ExpiredDate { get; set; }
        public DateTime StartedDate { get; set; }
        [Column("Facility_ID")]
        public long? FacilityId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
