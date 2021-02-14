using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Company
    {
        public Company()
        {
            Department = new HashSet<Department>();
            Patients = new HashSet<Patients>();
            RoomAllotment = new HashSet<RoomAllotment>();
            Rooms = new HashSet<Rooms>();
            Taxes = new HashSet<Taxes>();
            User = new HashSet<User>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int? CountryId { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string NumberId { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Bank { get; set; }
        public string BankAccount { get; set; }
        public byte[] Image { get; set; }
        public int? CreatorId { get; set; }
        public int? ModifierId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }

        public virtual Country Country { get; set; }
        public virtual ICollection<Department> Department { get; set; }
        public virtual ICollection<Patients> Patients { get; set; }
        public virtual ICollection<RoomAllotment> RoomAllotment { get; set; }
        public virtual ICollection<Rooms> Rooms { get; set; }
        public virtual ICollection<Taxes> Taxes { get; set; }
        public virtual ICollection<User> User { get; set; }
    }
}
