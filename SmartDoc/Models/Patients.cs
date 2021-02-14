using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Patients
    {
        public Patients()
        {
            RoomAllotment = new HashSet<RoomAllotment>();
        }

        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public int? CountryId { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime? Birthday { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public string Diagnoses { get; set; }
        public string BloodGroup { get; set; }
        public bool? Married { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Ssn { get; set; }
        public int? CreatorId { get; set; }
        public int? ModifierId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }

        public virtual Company Company { get; set; }
        public virtual Country Country { get; set; }
        public virtual ICollection<RoomAllotment> RoomAllotment { get; set; }
    }
}
