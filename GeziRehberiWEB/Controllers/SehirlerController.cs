using GeziRehberiWEB.Models.EntityFramework;
using GeziRehberiWEB.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GeziRehberiWEB.Controllers
{
    public class SehirlerController : Controller
    {
        GeziRehberiMVCEntities1 db = new GeziRehberiMVCEntities1();
        // GET: Sehirler
        [Authorize]
        public ActionResult SehirListele(int id)
        {
            var sehirler = db.Sehirler.Where(m => m.BolgeID == id).ToList();
            return View(sehirler);
        }

        public ActionResult TumSehirleriListele()
        {
            var tumsehirler = db.Sehirler.ToList();
            return View(tumsehirler);
        }

        public ActionResult SehirEkle()
        {
            SehirViewModel model = new SehirViewModel();
            model.bolgeler = db.Bolgeler.ToList();
            return View(model);
        }

        [HttpPost]
        public ActionResult SehirEkle(SehirViewModel yeniSehir)
        {

            if (Request.Files.Count > 0)
            {
                string dosyaAdi = Path.GetFileName(Request.Files[0].FileName);
                string uzanti = Path.GetExtension(Request.Files[0].FileName);
                string yol = "~/Images/" + dosyaAdi + uzanti;
                Request.Files[0].SaveAs(Server.MapPath(yol));
                yeniSehir.sehir.SehirFoto = "/Images/" + dosyaAdi + uzanti;
            }
            db.Sehirler.Add(yeniSehir.sehir);
            db.SaveChanges();
            return RedirectToAction("YonetimPaneli","Kullanicilar");
        }
    }
}