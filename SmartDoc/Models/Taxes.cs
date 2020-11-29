using System;
using System.Collections.Generic;

namespace SmartDoc.Models
{
    public partial class Taxes
    {
        public int Code { get; set; }
        public decimal Value { get; set; }
        public string NameBs { get; set; }
        public string NameEn { get; set; }
        public string Description { get; set; }
    }
}
