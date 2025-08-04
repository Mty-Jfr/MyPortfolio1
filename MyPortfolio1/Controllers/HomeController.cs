using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyPortfolio1.Models;

namespace MyPortfolio1.Controllers
{
    public class HomeController : Controller
    {

        private readonly List<portfolio> _portfolios = new List<portfolio>
        {
            new portfolio
            {
                Id = 1, Title = "KATANA", Image = "01.jpg", Description = "این اولین پروژه من بود!!!"
            },
            new portfolio
            {
                Id = 2, Title = "پیام رسان", Image = "02.jpg", Description = "پیام رسان اختصاصی گروه برنامه نویسان"
            },
            new portfolio
            {
                Id = 3, Title = "شبکه اجتماعی", Image = "03.jpg",
                Description = "شبکه اجتماعی ملی در راستای حمایت از تولید ملی"
            },
            new portfolio
            {
                Id = 4, Title = "درخواست غذا", Image = "04.jpg",
                Description = "اپلیکیشن درخواست آنلاین غذای نیمه آماده و آماده طبخ"
            }
        };


        public IActionResult Index()
        {

            ViewData["headingTitle"] = "به سایت شخصی حسین عباس آبادی خوش آمدید";

            ViewBag.headingText =
                "این سایت به جهت معرفی من به مشتریان و کسانی که می خواهند از خدمات سایت بهره مند شوند طراحی و پیاده سازی شده است";


            return View(_portfolios);
        }

        public IActionResult Contact()
        {
            var contact = new Contact()
            {
                Email = "Mty.Jfr@gmail.com",
                Mobile = "09128099518",
                Github = "github.com/Mty.jfr"
            };
            return View(contact);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
