using FinalProject.Models.DBContext;
using FinalProject.Models.Entities;
using FinalProject.Models.ViewModel.ArticleModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class ArticleController : Controller
    {
        ArticleContext _db = new ArticleContext();

        public IActionResult GetAll()
        {
            var articles = _db.Articles.ToList();
            return View(articles);
        }

        public IActionResult GetById(int id)
        {
            var article = _db.Articles.FirstOrDefault(x => x.Id == id);
            return View(article);
        }

        public IActionResult Create()
        {
            var vm = new ArticleModel
            {
                Article = new Article(),
                Authors = _db.Authors.ToList(),
                Departments = _db.Departments.ToList(),
                Topics = _db.Topics.ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(ArticleModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Authors = _db.Authors.ToList();
                vm.Topics = _db.Topics.ToList();
                vm.Departments = _db.Departments.ToList();
                return View(vm);
            }

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(vm.ImageFile.FileName).ToLowerInvariant();
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError(nameof(vm.ImageFile), "Only JPG/PNG/WEBP images are allowed.");
                    vm.Authors = _db.Authors.ToList();
                    vm.Topics = _db.Topics.ToList();
                    vm.Departments = _db.Departments.ToList();
                    return View(vm);
                }

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "articles");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var uniqueName = $"{Guid.NewGuid()}{ext}";

                var physicalPath = Path.Combine(folderPath, uniqueName);

                using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    vm.ImageFile.CopyTo(stream);
                }

                vm.Article.Image = $"/uploads/articles/{uniqueName}";
            }

            _db.Articles.Add(vm.Article);
            _db.SaveChanges();

            return RedirectToAction("GetAll");
        }

        public IActionResult Edit(int id)
        {
            var article = _db.Articles.FirstOrDefault(x => x.Id == id);
            var vm = new ArticleModel
            {
                Article = article,
                Authors = _db.Authors.ToList(),
                Departments = _db.Departments.ToList(),
                Topics = _db.Topics.ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Update(ArticleModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Authors = _db.Authors.ToList();
                vm.Topics = _db.Topics.ToList();
                vm.Departments = _db.Departments.ToList();
                return View(vm);
            }

            var article = _db.Articles.FirstOrDefault(a => a.Id == vm.Article.Id);
            if (article == null) return NotFound();

            article.Name = vm.Article.Name;
            article.PublishDate = vm.Article.PublishDate;
            article.AuthorId = vm.Article.AuthorId;
            article.TopicId = vm.Article.TopicId;
            article.DepartmentId = vm.Article.DepartmentId;

            if (vm.ImageFile != null && vm.ImageFile.Length > 0)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(vm.ImageFile.FileName).ToLowerInvariant();
                if (!allowed.Contains(ext))
                {
                    ModelState.AddModelError(nameof(vm.ImageFile), "Only JPG/PNG/WEBP images are allowed.");
                    vm.Authors = _db.Authors.ToList();
                    vm.Topics = _db.Topics.ToList();
                    vm.Departments = _db.Departments.ToList();
                    return View(vm);
                }

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "articles");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var uniqueName = $"{Guid.NewGuid()}{ext}";
                var physicalPath = Path.Combine(folderPath, uniqueName);

                using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    vm.ImageFile.CopyTo(stream);
                }

                if (!string.IsNullOrWhiteSpace(article.Image))
                {
                    var oldPhysical = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", article.Image.TrimStart('/'));
                    if (System.IO.File.Exists(oldPhysical))
                        System.IO.File.Delete(oldPhysical);
                }

                article.Image = $"/uploads/articles/{uniqueName}";
            }

            _db.SaveChanges();
            return RedirectToAction("GetAll");
        }



        public IActionResult Delete(int id)
        {
            var article = _db.Articles.FirstOrDefault(x => x.Id == id);
            if (article != null)
            {
                _db.Articles.Remove(article);
                _db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }

        public IActionResult Archive(int id)
        {
            var article = _db.Articles.FirstOrDefault(x => x.Id == id);
            if (article != null)
            {
                article.IsArchived = true;
                _db.Articles.Update(article);
                _db.SaveChanges();
            }
            return RedirectToAction("Archived");
        }

        public IActionResult Archived()
        {
            var archivedArticles = _db.Articles
                .IgnoreQueryFilters()
                .Where(a => a.IsArchived)
                .ToList();
            return View(archivedArticles);
        }

        public IActionResult Restore(int id)
        {
            var article = _db.Articles
                .IgnoreQueryFilters()
                .FirstOrDefault(a => a.Id == id);

            if (article != null)
            {
                article.IsArchived = false;
                _db.Articles.Update(article);
                _db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }

    }
}
