using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace Satistemsilcisi4.Models
{
    public class Gorusme
    {
        public int Id { get; set; }

        
        public int SirketId { get; set; }
        public virtual Sirket Sirket { get; set; }

        [DataType(DataType.Date)]
        public DateTime GorusmeTarihi { get; set; }

        public string GorusmeNotu { get; set; }

       
        public string GorusmeTuru { get; set; }

        [DataType(DataType.Date)]
        public DateTime? SonrakiAksiyonTarihi { get; set; }
    }
}