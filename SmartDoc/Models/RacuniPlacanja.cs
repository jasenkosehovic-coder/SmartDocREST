using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class RacuniPlacanja
    {
        public int Id { get; set; }
        public string NacinPlacanja { get; set; }
        public int Racun { get; set; }
        public decimal Iznos { get; set; }

        public virtual NacinPlacanja NacinPlacanjaNavigation { get; set; }
        public virtual Racuni RacunNavigation { get; set; }
    }
}
