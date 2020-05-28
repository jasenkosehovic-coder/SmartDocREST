using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Roba
    {
        public Roba()
        {
            RacuniStavke = new HashSet<RacuniStavke>();
        }

        public int Id { get; set; }
        public string Sifra { get; set; }
        public string Naziv { get; set; }
        public string Barcode { get; set; }
        public int Pdvstopa { get; set; }
        public decimal? Zaliha { get; set; }
        public string Opis { get; set; }
        public decimal Popust { get; set; }
        public decimal? FakturnaCijena { get; set; }
        public decimal? Mpc { get; set; }
        public string Mjera { get; set; }
        public decimal? StopaMarze { get; set; }
        public string TipRobe { get; set; }
        public int? KreatorId { get; set; }
        public int? ModifikatorId { get; set; }
        public DateTime? VrijemeModifikacije { get; set; }
        public DateTime? VrijemeKreiranja { get; set; }

        public virtual Korisnici Kreator { get; set; }
        public virtual Korisnici Modifikator { get; set; }
        public virtual Pdvstope PdvstopaNavigation { get; set; }
        public virtual TipoviRobe TipRobeNavigation { get; set; }
        public virtual ICollection<RacuniStavke> RacuniStavke { get; set; }
    }
}
