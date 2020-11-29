using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Country
    {
        public Country()
        {
            Company = new HashSet<Company>();
            Patients = new HashSet<Patients>();
        }

        public int Id { get; set; }
        public string NameBs { get; set; }
        public string NameEn { get; set; }

        public virtual ICollection<Company> Company { get; set; }
        public virtual ICollection<Patients> Patients { get; set; }
    }
}
