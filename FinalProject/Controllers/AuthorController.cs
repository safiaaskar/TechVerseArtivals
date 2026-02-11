using FinalProject.Models.DBContext;
using FinalProject.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class AuthorController : Controller
    {
        ArticleContext _db = new ArticleContext();

        public IActionResult GetAll()
        {
            var authors = _db.Authors.ToList();
            return View(authors);
        }

        public IActionResult GetById(int id)
        {
            var author = _db.Authors.FirstOrDefault(x => x.Id == id);
            return View(author);
        }
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_db.Departments.ToList(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Author author)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(_db.Departments.ToList(), "Id", "Name");
                return View(author);
            }

            _db.Authors.Add(author);
            _db.SaveChanges();
            return RedirectToAction("GetAll");
        }

        public IActionResult Edit(int id)
        {
            var author = _db.Authors.FirstOrDefault(x => x.Id == id);
            if (author == null) return NotFound();

            ViewBag.Departments = new SelectList(_db.Departments.ToList(), "Id", "Name", author.DepartmentId);
            return View(author);
        }

        [HttpPost]
        public IActionResult Update(Author authorNew)
        {
            if (ModelState.IsValid)
            {
                _db.Authors.Update(authorNew);
                _db.SaveChanges();
                return RedirectToAction("GetAll");
            }

            ViewBag.Departments = new SelectList(_db.Departments.ToList(), "Id", "Name", authorNew.DepartmentId);
            return View(authorNew);
        }


        public IActionResult Delete(int id)
        {
            var author = _db.Authors
                .IgnoreQueryFilters()
                .FirstOrDefault(x => x.Id == id);

            if (author == null)
            {
                return NotFound();
            }

            _db.Authors.Remove(author);
            _db.SaveChanges();

            return RedirectToAction("GetAll");
        }

        public IActionResult Archive(int id)
        {
            var author = _db.Authors.FirstOrDefault(x => x.Id == id);
            if (author != null)
            {
                author.IsArchived = true;
                _db.Authors.Update(author);
                _db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }

        public IActionResult Archived()
        {
            var archivedAuthors = _db.Authors
                .IgnoreQueryFilters()
                .Where(a => a.IsArchived)
                .ToList();
            return View(archivedAuthors);
        }

        public IActionResult Restore(int id)
        {
            var author = _db.Authors
                .IgnoreQueryFilters()
                .FirstOrDefault(a => a.Id == id);

            if (author != null)
            {
                author.IsArchived = false;
                _db.Authors.Update(author);
                _db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }

    }
}

