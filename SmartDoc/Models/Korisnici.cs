using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Korisnici
    {
        public Korisnici()
        {
            InverseKreator = new HashSet<Korisnici>();
            InverseModifikator = new HashSet<Korisnici>();
            PacijentiKreator = new HashSet<Pacijenti>();
            PacijentiModifikator = new HashSet<Pacijenti>();
            RacuniKreator = new HashSet<Racuni>();
            RacuniModifikator = new HashSet<Racuni>();
            RacuniStavkeDoktor = new HashSet<RacuniStavke>();
            RacuniStavkeKreator = new HashSet<RacuniStavke>();
            RacuniStavkeModifikator = new HashSet<RacuniStavke>();
            RobaKreator = new HashSet<Roba>();
            RobaModifikator = new HashSet<Roba>();
        }

        public int Id { get; set; }
        public string ImePrezime { get; set; }
        public string KorisnickoIme { get; set; }
        public string Lozinka { get; set; }
        public string Pol { get; set; }
        public string Mail { get; set; }
        public string Telefon { get; set; }
        public string Adresa { get; set; }
        public DateTime? Rodjendan { get; set; }
        public string Odjel { get; set; }
        public string Specijalizacija { get; set; }
        public bool Administrator { get; set; }
        public bool Doktor { get; set; }
        public string Funkcija { get; set; }
        public string Diploma { get; set; }
        public string Iskustvo { get; set; }
        public string Edukacija { get; set; }
        public string Opis { get; set; }
        public bool? Prijavljen { get; set; }
        public DateTime? ZadnjaPrijava { get; set; }
        public byte[] Slika { get; set; }
        public bool? Aktivan { get; set; }
        public int? KreatorId { get; set; }
        public int? ModifikatorId { get; set; }
        public DateTime? VrijemeKreiranja { get; set; }
        public DateTime VrijemeModifikacije { get; set; }

        public virtual Korisnici Kreator { get; set; }
        public virtual Korisnici Modifikator { get; set; }
        public virtual Odjeli OdjelNavigation { get; set; }
        public virtual ICollection<Korisnici> InverseKreator { get; set; }
        public virtual ICollection<Korisnici> InverseModifikator { get; set; }
        public virtual ICollection<Pacijenti> PacijentiKreator { get; set; }
        public virtual ICollection<Pacijenti> PacijentiModifikator { get; set; }
        public virtual ICollection<Racuni> RacuniKreator { get; set; }
        public virtual ICollection<Racuni> RacuniModifikator { get; set; }
        public virtual ICollection<RacuniStavke> RacuniStavkeDoktor { get; set; }
        public virtual ICollection<RacuniStavke> RacuniStavkeKreator { get; set; }
        public virtual ICollection<RacuniStavke> RacuniStavkeModifikator { get; set; }
        public virtual ICollection<Roba> RobaKreator { get; set; }
        public virtual ICollection<Roba> RobaModifikator { get; set; }
    }
}
