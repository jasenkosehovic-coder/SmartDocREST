using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Odjeli
    {
        public Odjeli()
        {
            Korisnici = new HashSet<Korisnici>();
        }

        public string Sifra { get; set; }
        public string NazivBs { get; set; }
        public string NazivEn { get; set; }

        public virtual ICollection<Korisnici> Korisnici { get; set; }
    }
}
