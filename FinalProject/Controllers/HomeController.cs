using FinalProject.Models;
using FinalProject.Models.DBContext;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FinalProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ArticleContext _db;

            public HomeController(ArticleContext db)
            {
                _db = db;
            }

            public IActionResult Index()
            {
                var latestArticles = _db.Articles
                    .OrderByDescending(a => a.PublishDate)
                    .Take(6)
                    .ToList();

                return View(latestArticles);
            }

            public IActionResult Privacy()
            {
                return View();
            }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
