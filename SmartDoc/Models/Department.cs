using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Department
    {
        public Department()
        {
            User = new HashSet<User>();
        }

        public string Code { get; set; }
        public int? CompanyId { get; set; }
        public string NameBs { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public byte[] Image { get; set; }

        public virtual Company Company { get; set; }
        public virtual ICollection<User> User { get; set; }
    }
}
