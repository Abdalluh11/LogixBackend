using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.Hotel
{
    public partial class HotWaitlistDto
    {
        
        [Column("ID")]
        public long Id { get; set; }

        [Column("Hot_GuestID")]
        public long HotGuestId { get; set; }

        [Column("Hot_RoomTypeID")]
        public long HotRoomTypeId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? WaitlistDate { get; set; }

        public int Priority { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public partial class HotWaitlistEditDto
    {
        [Column("ID")]
        public long Id { get; set; }

        [Column("Hot_GuestID")]
        public long HotGuestId { get; set; }

        [Column("Hot_RoomTypeID")]
        public long HotRoomTypeId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? WaitlistDate { get; set; }

        public int Priority { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
