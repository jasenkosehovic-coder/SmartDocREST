using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class TipoviRobe
    {
        public TipoviRobe()
        {
            Roba = new HashSet<Roba>();
        }

        public string Sifra { get; set; }
        public string NazivBs { get; set; }
        public string NazivEn { get; set; }

        public virtual ICollection<Roba> Roba { get; set; }
    }
}
