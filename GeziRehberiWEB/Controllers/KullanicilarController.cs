using GeziRehberiWEB.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace GeziRehberiWEB.Controllers
{
    public class KullanicilarController : Controller
    {
        GeziRehberiMVCEntities1 db = new GeziRehberiMVCEntities1();
        // GET: Kullanicilar
        public ActionResult Giris()
        {

            return View();
        }

        [HttpPost]
        public ActionResult Giris(Kullanicilar kullanici)
        {
            var girisYapan = db.Kullanicilar.FirstOrDefault(x=>x.KullaniciAdi == kullanici.KullaniciAdi && x.Sifre==kullanici.Sifre);
            if (girisYapan != null)
            {
                Session["user"] = girisYapan;
                FormsAuthentication.SetAuthCookie(girisYapan.KullaniciAdi, false);
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Mesaj = "Hatalı Kullanıcı Adı veya Şifre";
            return View();
        }

        public ActionResult Cikis()
        {
            FormsAuthentication.SignOut();
            Session["user"] = null;
            return RedirectToAction("Giris","Kullanicilar");
        }

        public ActionResult Kayit()
        {

            return View();
        }

        [HttpPost]
        public ActionResult Kayit(Kullanicilar yeniKullanici)
        {
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.KullaniciAdi == yeniKullanici.KullaniciAdi);
            if (kullanici == null)
            {
                var user = yeniKullanici;
                Session["user"] = yeniKullanici;
                user.DogumTarihi = DateTime.Now;
                db.Kullanicilar.Add(user);
                db.SaveChanges();
                FormsAuthentication.SetAuthCookie(yeniKullanici.KullaniciAdi, false);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Mesaj = "Bu Kullanıcı Adı Kullanılıyor";
                return View(yeniKullanici);
            }
        }

        public ActionResult Profilim()
        {
            var user = Session["user"] as Kullanicilar;
            var kullanici = db.Kullanicilar.Find(user.ID);
            return View(kullanici);
        }

        [HttpPost]
        public ActionResult ProfilFotoEkle(Kullanicilar kullanici)
        {
            var user = db.Kullanicilar.Find(kullanici.ID);
            if (Request.Files.Count > 0)
            {
                string dosyaAdi = Path.GetFileName(Request.Files[0].FileName);
                string uzanti = Path.GetExtension(Request.Files[0].FileName);
                string yol = "~/Images/" + dosyaAdi + uzanti;
                if (dosyaAdi != "" && uzanti != "")
                {
                    Request.Files[0].SaveAs(Server.MapPath(yol));
                    user.ProfilFoto = "/Images/" + dosyaAdi + uzanti;
                }
            }
            db.SaveChanges();
            return RedirectToAction("Profilim", "Kullanicilar");
        }

        public ActionResult YonetimPaneli()
        {
            return View();
        }

        public ActionResult KullaniciEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult KullaniciEkle(Kullanicilar yeniKullanici)
        {
            var kullanici = db.Kullanicilar.FirstOrDefault(x => x.KullaniciAdi == yeniKullanici.KullaniciAdi);
            if (kullanici == null)
            {
                var user = yeniKullanici;
                user.DogumTarihi = DateTime.Now;
                db.Kullanicilar.Add(user);
                db.SaveChanges();
                return RedirectToAction("YonetimPaneli", "Kullanicilar");
            }
            else
            {
                ViewBag.Mesaj = "Bu Kullanıcı Adı Kullanılıyor";
                return View(yeniKullanici);
            }
        }

        public ActionResult KullanicilariListele()
        {
            var model = db.Kullanicilar.ToList();
            return View(model);
        }


    }
}