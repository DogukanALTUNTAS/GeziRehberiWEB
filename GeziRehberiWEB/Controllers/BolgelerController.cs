using GeziRehberiWEB.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GeziRehberiWEB.Controllers
{
    public class BolgelerController : Controller
    {
        GeziRehberiMVCEntities1 db = new GeziRehberiMVCEntities1();
        // GET: Bolgeler
        public ActionResult BolgeleriListele()
        {
            var model = db.Bolgeler.ToList();
            return View(model);
        }

        public ActionResult BolgeEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult BolgeEkle(Bolgeler yeniBolge)
        {
            if (Request.Files.Count > 0)
            {
                string dosyaAdi = Path.GetFileName(Request.Files[0].FileName);
                string uzanti = Path.GetExtension(Request.Files[0].FileName);
                string yol = "~/Images/" + dosyaAdi + uzanti;
                Request.Files[0].SaveAs(Server.MapPath(yol));
                yeniBolge.BolgeFoto = "/Images/" + dosyaAdi + uzanti;
            }

            db.Bolgeler.Add(yeniBolge);
            db.SaveChanges();
            return RedirectToAction("YonetimPaneli", "Kullanicilar");
        }
    }
}