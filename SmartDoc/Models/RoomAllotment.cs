using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class RoomAllotment
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int RoomId { get; set; }
        public int PatientId { get; set; }
        public DateTime? AdmitDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public int? CreatorId { get; set; }
        public int? ModifierId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }

        public virtual Company Company { get; set; }
        public virtual Patients Patient { get; set; }
        public virtual Rooms Room { get; set; }
    }
}
