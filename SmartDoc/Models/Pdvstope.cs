using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Pdvstope
    {
        public Pdvstope()
        {
            RacuniStavke = new HashSet<RacuniStavke>();
            Roba = new HashSet<Roba>();
        }

        public int Sifra { get; set; }
        public decimal Stopa { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }

        public virtual ICollection<RacuniStavke> RacuniStavke { get; set; }
        public virtual ICollection<Roba> Roba { get; set; }
    }
}
