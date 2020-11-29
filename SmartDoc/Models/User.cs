using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class User
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime? Birthday { get; set; }
        public string DepartmentId { get; set; }
        public string Specialization { get; set; }
        public bool Admin { get; set; }
        public bool Doctor { get; set; }
        public string TitleId { get; set; }
        public string Degree { get; set; }
        public string Experience { get; set; }
        public string Education { get; set; }
        public string Description { get; set; }
        public bool? LoggedIn { get; set; }
        public DateTime? LastLogIn { get; set; }
        public byte[] Image { get; set; }
        public bool? Active { get; set; }
        public int? CreatorId { get; set; }
        public int? ModifierId { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }

        public virtual Company Company { get; set; }
        public virtual Department Department { get; set; }
        public virtual Title Title { get; set; }
    }
}
