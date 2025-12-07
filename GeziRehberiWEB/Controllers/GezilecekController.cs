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
    public class GezilecekController : Controller
    {
        GeziRehberiMVCEntities1 db = new GeziRehberiMVCEntities1();
        // GET: Gezilecek
        public ActionResult GezilecekListele(int id)
        {
            var gezilecekYerler = db.GezilecekYerler.Where(m => m.SehirID == id).ToList();
            return View(gezilecekYerler);
        }

        public ActionResult GezilecekEkle()
        {
            GezilecekViewModel gezilecekViewModel = new GezilecekViewModel();
            gezilecekViewModel.sehir = db.Sehirler.ToList();
            return View(gezilecekViewModel);
        }

        [HttpPost]
        public ActionResult GezilecekEkle(GezilecekViewModel yeniGezilecek)
        {
            GezilecekYerler eklenecekYer = new GezilecekYerler();
            eklenecekYer = yeniGezilecek.gezilecek;

            db.GezilecekYerler.Add(eklenecekYer);
            db.SaveChanges();
            return RedirectToAction("FotoEkle","Fotograf", eklenecekYer);
        }

        public ActionResult TumGezilecekleriListele()
        {
            var tumGezilecek = db.GezilecekYerler.ToList();
            return View(tumGezilecek);
        }
    }
}