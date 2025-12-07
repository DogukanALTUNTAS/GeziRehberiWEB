using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using GeziRehberiWEB.Models.EntityFramework;

namespace GeziRehberiWEB.ViewModels
{
    public class GezilecekViewModel
    {

        public GezilecekYerler gezilecek { get; set; }

        public List<Sehirler> sehir { get; set; }

        public List<Fotograflar> fotograf { get; set; }

    }
}