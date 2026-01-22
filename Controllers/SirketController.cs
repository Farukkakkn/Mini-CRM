using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Satistemsilcisi4.Models;


namespace Satistemsilcisi4.Controllers
{
    public class SirketController : Controller
    { //db uygulama
        UygulamaContext db = new UygulamaContext();

        public ActionResult Index()
        {
            var liste = db.Sirketler.ToList();
            return View(liste);
        }

       //oluşturmak için
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Sirket s)
        {
            s.OlusturulmaTarihi = DateTime.Now;
            db.Sirketler.Add(s);
            db.SaveChanges();
            return RedirectToAction("Index");

        }
        //silme
        public ActionResult Delete(int id)
        {
            var s = db.Sirketler.Find(id);
            if (s == null) return HttpNotFound();

            db.Sirketler.Remove(s);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // düzenleme sayfasını aç
        public ActionResult Edit(int id)
        {
            var s = db.Sirketler.Find(id);
            if (s == null) return HttpNotFound();

            return View(s);
        }

        // düzenlemeyi kaydet
        [HttpPost]
        public ActionResult Edit(Sirket s)
        {
            var eski = db.Sirketler.Find(s.Id);
            if (eski == null) return HttpNotFound();

            eski.Ad = s.Ad;
            eski.YetkiliKisi = s.YetkiliKisi;
            eski.Telefon = s.Telefon;
            eski.Email = s.Email;

            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Details(int id)
        {
            var sirket = db.Sirketler
                           .Include("Gorusmeler")
                           .FirstOrDefault(x => x.Id == id);

            return View(sirket);
        }


    }
}