using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Racuni
    {
        public Racuni()
        {
            RacuniPlacanja = new HashSet<RacuniPlacanja>();
            RacuniStavke = new HashSet<RacuniStavke>();
        }

        public int Id { get; set; }
        public DateTime Datum { get; set; }
        public decimal Vrijednost { get; set; }
        public decimal Iznos { get; set; }
        public bool Isprintan { get; set; }
        public bool? Storniran { get; set; }
        public int? Pacijent { get; set; }
        public decimal Popust { get; set; }
        public decimal IznosPopusta { get; set; }
        public int? BrojFisk { get; set; }
        public int? BrojKase { get; set; }
        public int? KreatorId { get; set; }
        public int? ModifikatorId { get; set; }
        public DateTime? VrijemeModifikacije { get; set; }
        public DateTime? VrijemeKreiranja { get; set; }

        public virtual Korisnici Kreator { get; set; }
        public virtual Korisnici Modifikator { get; set; }
        public virtual Pacijenti PacijentNavigation { get; set; }
        public virtual ICollection<RacuniPlacanja> RacuniPlacanja { get; set; }
        public virtual ICollection<RacuniStavke> RacuniStavke { get; set; }
    }
}
