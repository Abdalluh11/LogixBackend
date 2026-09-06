using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{
    public partial class TGradesDto
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        public int NumberOfSections { get; set; }
        //[Column(TypeName = "datetime")]
        //public DateTime CreatedOn { get; set; }
        //public bool IsDeleted { get; set; }
    }
    public partial class TGradeEditDto
    {
        [Key]

        public int Id { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        public int NumberOfSections { get; set; }
        //[Column(TypeName = "datetime")]
        //public DateTime CreatedOn { get; set; }
        //public bool IsDeleted { get; set; }

    }
}
