using GeziRehberiWEB.Models.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GeziRehberiWEB.ViewModels
{
    public class SehirViewModel
    {
        public Sehirler sehir { get; set; }

        public List<Bolgeler> bolgeler { get; set; }
    }
}