using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GeziRehberiWEB.Models.EntityFramework;

namespace GeziRehberiWEB.Controllers
{
    public class FotografController : Controller
    {
        GeziRehberiMVCEntities1 db = new GeziRehberiMVCEntities1();
        // GET: Fotograf
        public ActionResult FotoEkle(GezilecekYerler yeniGezilecek)
        {
            Fotograflar foto = new Fotograflar();
            foto.GezilecekYerID = yeniGezilecek.ID;
            return View(foto);
        }
        [HttpPost]
        public ActionResult FotoEkle(Fotograflar yeniFoto)
        {
            if (Request.Files.Count > 0)
            {
                string dosyaAdi = Path.GetFileName(Request.Files[0].FileName);
                string uzanti = Path.GetExtension(Request.Files[0].FileName);
                string yol = "~/Images/" + dosyaAdi + uzanti;
                Request.Files[0].SaveAs(Server.MapPath(yol));
                yeniFoto.FotografYolu = "/Images/" + dosyaAdi + uzanti;
            }
            db.Fotograflar.Add(yeniFoto);
            db.SaveChanges();
            return RedirectToAction("Index","Home");
        }
    }
}