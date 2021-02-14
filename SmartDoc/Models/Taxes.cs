using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Taxes
    {
        public int Code { get; set; }
        public int CompanyId { get; set; }
        public decimal Value { get; set; }
        public string NameBs { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }

        public virtual Company Company { get; set; }
    }
}
