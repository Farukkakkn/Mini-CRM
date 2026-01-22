using System.Linq;
using System.Web.Mvc;
using Satistemsilcisi4.Models;

namespace Satistemsilcisi4.Controllers
{      // db uygulama
    public class GorusmeController : Controller
    {
        UygulamaContext db = new UygulamaContext();

        public ActionResult Index()
        {
            var liste = db.Gorusmeler.ToList();
            return View(liste);
        }

        // Form
        public ActionResult Create(int? sirketId)
        {
            ViewBag.Sirketler = new SelectList(db.Sirketler.ToList(), "Id", "Ad", sirketId);

            var model = new Gorusme
            {
                SirketId = sirketId ?? 0
            };

            return View(model);
        }

        // Kaydetmek
        [HttpPost]
        public ActionResult Create(Gorusme g)
        {
            if (g.SirketId == 0)
            {
                ViewBag.Sirketler = new SelectList(db.Sirketler.ToList(), "Id", "Ad");
                ModelState.AddModelError("", "Lütfen firma seçiniz.");
                return View(g);
            }

            db.Gorusmeler.Add(g);
            db.SaveChanges();

            return RedirectToAction("Details", "Sirket", new { id = g.SirketId });
        }
    }
}
