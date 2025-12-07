using GeziRehberiWEB.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GeziRehberiWEB.Models.EntityFramework;

namespace GeziRehberiWEB.Controllers
{
    public class FavoriController : Controller
    {
        GeziRehberiMVCEntities1 db = new GeziRehberiMVCEntities1();
        // GET: Favori
        public ActionResult FavorilereEkle(int id)
        {
            var gezilecek = db.GezilecekYerler.Find(id);
            var kisi = Session["user"] as Kullanicilar;
            Favoriler favori = new Favoriler();
            favori.GezilecekYerID = gezilecek.ID;
            favori.KullaniciID = kisi.ID;
            db.Favoriler.Add(favori);
            db.SaveChanges();
            return RedirectToAction("TumGezilecekleriListele", "Gezilecek");
        }

        public ActionResult Favorilerim()
        {
            var user = Session["user"] as Kullanicilar;
            var favorilerim = db.Favoriler.Where(m => m.KullaniciID == user.ID).ToList();
            List<GezilecekYerler> favGezilecekYerlerim = new List<GezilecekYerler>();
            foreach(var gezilecekler in favorilerim)
            {
                var gezileceklers = db.GezilecekYerler.Where(m => m.ID == gezilecekler.GezilecekYerler.ID).OrderByDescending(m => m.ID).ToList();
                foreach(var gezi in gezileceklers)
                {
                    favGezilecekYerlerim.Add(gezi);
                }
            }
            
            return View(favGezilecekYerlerim);
        }

        public ActionResult FavorilerimdenCikar(int id)
        {
            var user = Session["user"] as Kullanicilar;
            var favdanCikacakYerID = db.GezilecekYerler.FirstOrDefault(m=>m.ID == id);
            var silinecekFav = db.Favoriler.FirstOrDefault(m => m.KullaniciID == user.ID && m.GezilecekYerID == favdanCikacakYerID.ID);
            db.Favoriler.Remove(silinecekFav);
            db.SaveChanges();
            return RedirectToAction("Favorilerim", "Favori");
        }
    }
}