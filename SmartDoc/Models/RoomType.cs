using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class RoomType
    {
        public RoomType()
        {
            Rooms = new HashSet<Rooms>();
        }

        public string Code { get; set; }
        public string TypeBs { get; set; }
        public string TypeEn { get; set; }

        public virtual ICollection<Rooms> Rooms { get; set; }
    }
}
