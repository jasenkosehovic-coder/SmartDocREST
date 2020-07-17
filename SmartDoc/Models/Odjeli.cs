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
        public string Opis { get; set; }
        public string Telefon { get; set; }
        public byte[] Slika { get; set; }

        public virtual ICollection<Korisnici> Korisnici { get; set; }
    }
}
