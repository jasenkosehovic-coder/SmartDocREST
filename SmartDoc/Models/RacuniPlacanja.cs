using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class RacuniPlacanja
    {
        public string NacinPlacanje { get; set; }
        public int Racun { get; set; }
        public decimal Iznos { get; set; }

        public virtual NacinPlacanja NacinPlacanjeNavigation { get; set; }
        public virtual Racuni RacunNavigation { get; set; }
    }
}
