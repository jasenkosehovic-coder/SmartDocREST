using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Pacijenti
    {
        public Pacijenti()
        {
            Racuni = new HashSet<Racuni>();
        }

        public int Id { get; set; }
        public string Naziv { get; set; }
        public string Drzava { get; set; }
        public string Mjesto { get; set; }
        public string Adresa { get; set; }
        public string Pol { get; set; }
        public DateTime? DatumRodjenja { get; set; }
        public string KrvnaGrupa { get; set; }
        public string Mail { get; set; }
        public string Telefon { get; set; }
        public string Tip { get; set; }
        public string Racun { get; set; }
        public string Pdv { get; set; }
        public string Idb { get; set; }
        public int? KreatorId { get; set; }
        public int? ModifikatorId { get; set; }
        public DateTime? VrijemeKreiranja { get; set; }
        public DateTime VrijemeModifikacije { get; set; }

        public virtual Drzave DrzavaNavigation { get; set; }
        public virtual Korisnici Kreator { get; set; }
        public virtual Korisnici Modifikator { get; set; }
        public virtual ICollection<Racuni> Racuni { get; set; }
    }
}
