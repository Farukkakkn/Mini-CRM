using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;


namespace Satistemsilcisi4.Models
{
    public class UygulamaContext : DbContext
    {
        public DbSet<Sirket> Sirketler { get; set; }
        public DbSet<Gorusme> Gorusmeler { get; set; }

    }
}