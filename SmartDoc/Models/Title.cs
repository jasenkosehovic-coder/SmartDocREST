using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Title
    {
        public Title()
        {
            User = new HashSet<User>();
        }

        public string Code { get; set; }
        public string NameBs { get; set; }
        public string NameEn { get; set; }

        public virtual ICollection<User> User { get; set; }
    }
}
