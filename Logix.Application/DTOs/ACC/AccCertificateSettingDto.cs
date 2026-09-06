using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.ACC
{
    //public string? PeriodStartDateHijri { get; set; }
    //[CustomRequired("FinStartDateValidation")]
    //[CustomDisplay("NumbringType", "Acc")]

    public  class AccCertificateSettingDto
    {
        public long Id { get; set; }
        public string? Csr { get; set; }
        public string? PrivateKey { get; set; }
        public string? Secret { get; set; }
        public string? Certificate { get; set; }
        public string? UserName { get; set; }
        public DateTime ExpiredDate { get; set; }
        public DateTime StartedDate { get; set; }
        public long? FacilityId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }

    } 
    public  class AccCertificateSettingEditDto
    {
        public long Id { get; set; }
        public string? Csr { get; set; }
        public string? PrivateKey { get; set; }
        public string? Secret { get; set; }
        public string? Certificate { get; set; }
        public string? UserName { get; set; }
        public DateTime ExpiredDate { get; set; }
        public DateTime StartedDate { get; set; }
        public long? FacilityId { get; set; }

        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
