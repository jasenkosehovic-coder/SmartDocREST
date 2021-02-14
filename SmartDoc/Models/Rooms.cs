using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Rooms
    {
        public Rooms()
        {
            RoomAllotment = new HashSet<RoomAllotment>();
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string RoomType { get; set; }
        public string RoomNumber { get; set; }
        public int? Floor { get; set; }
        public int? Capacity { get; set; }
        public bool? Available { get; set; }
        public string Phone { get; set; }
        public string Description { get; set; }
        public int? CreatorId { get; set; }
        public int? ModifierId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }

        public virtual Company Company { get; set; }
        public virtual RoomType RoomTypeNavigation { get; set; }
        public virtual ICollection<RoomAllotment> RoomAllotment { get; set; }
    }
}
