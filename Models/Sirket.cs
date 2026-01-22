using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Satistemsilcisi4.Models
{
    public class Sirket
  {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string YetkiliKisi { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
        public virtual ICollection<Gorusme> Gorusmeler { get; set; }


    }
}