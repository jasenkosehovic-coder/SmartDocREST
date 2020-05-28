using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Drzave
    {
        public Drzave()
        {
            Pacijenti = new HashSet<Pacijenti>();
        }

        public string Sifra { get; set; }
        public string NazivBs { get; set; }
        public string NazivEn { get; set; }

        public virtual ICollection<Pacijenti> Pacijenti { get; set; }
    }
}
