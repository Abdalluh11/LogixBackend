using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.Hotel
{
   public partial class HotWelcomeKitItemDto
    {
        public long Id { get; set; }

        
        public long HotWelcomeKitId { get; set; }

       
        public string ItemName { get; set; } = null!;

        public int? Quantity { get; set; }

        public long? CreatedBy { get; set; }

       
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public partial class HotWelcomeKitItemEditDto
    {
        
        public long Id { get; set; }


        public long HotWelcomeKitId { get; set; }


        public string ItemName { get; set; } = null!;

        public int? Quantity { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

    //public partial class HotWelcomeKitItemAddDto
    //{
    //    public long Id { get; set; }


    //    public long HotWelcomeKitId { get; set; }


    //    public string ItemName { get; set; } = null!;

    //    public int? Quantity { get; set; }

    //    public long? CreatedBy { get; set; }

    //    [Column(TypeName = "datetime")]
    //    public DateTime? CreatedOn { get; set; }

    //    public long? ModifiedBy { get; set; }

    //    [Column(TypeName = "datetime")]
    //    public DateTime? ModifiedOn { get; set; }

    //    public bool? IsDeleted { get; set; }
    //}
}
