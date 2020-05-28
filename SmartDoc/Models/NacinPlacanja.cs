using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class NacinPlacanja
    {
        public NacinPlacanja()
        {
            RacuniPlacanja = new HashSet<RacuniPlacanja>();
        }

        public string Sifra { get; set; }
        public string NazivBs { get; set; }
        public string NazivEn { get; set; }

        public virtual ICollection<RacuniPlacanja> RacuniPlacanja { get; set; }
    }
}
