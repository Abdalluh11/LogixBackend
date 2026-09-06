using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{


    [Table("T_Grades")]
    public partial class TGrade
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string Name { get; set; } = null!;

        public int NumberOfSections { get; set; }
        //public long CreatedBy { get; set; }
        //[Column(TypeName = "datetime")]
        //public DateTime CreatedOn { get; set; }
        //public bool IsDeleted { get; set; }
    }
}
