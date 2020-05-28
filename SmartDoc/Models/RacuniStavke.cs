using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class RacuniStavke
    {
        public int Id { get; set; }
        public int RacunId { get; set; }
        public int RobaId { get; set; }
        public decimal Kolicina { get; set; }
        public int Pdvstopa { get; set; }
        public decimal Cijena { get; set; }
        public decimal Vrijednost { get; set; }
        public decimal Iznos { get; set; }
        public int? DoktorId { get; set; }
        public bool? Stornirano { get; set; }
        public decimal Popust { get; set; }
        public decimal IznosPopusta { get; set; }
        public int? KreatorId { get; set; }
        public int? ModifikatorId { get; set; }
        public DateTime? VrijemeModifikacije { get; set; }
        public DateTime? VrijemeKreiranja { get; set; }

        public virtual Korisnici Doktor { get; set; }
        public virtual Korisnici Kreator { get; set; }
        public virtual Korisnici Modifikator { get; set; }
        public virtual Pdvstope PdvstopaNavigation { get; set; }
        public virtual Racuni Racun { get; set; }
        public virtual Roba Roba { get; set; }
    }
}
