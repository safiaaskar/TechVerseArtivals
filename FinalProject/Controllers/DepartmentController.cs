using FinalProject.Models.DBContext;
using FinalProject.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class DepartmentController : Controller
    {
        ArticleContext _db = new ArticleContext();

        public IActionResult GetAll()
        {
            var departments = _db.Departments.ToList();
            return View(departments);
        }

        public IActionResult GetById(int id)
        {
            var department = _db.Departments.FirstOrDefault(x => x.Id == id);
            return View(department);
        }

        public IActionResult Create()
        {
            ViewBag.Authors = new SelectList(_db.Authors.ToList(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                _db.Departments.Add(department);
                _db.SaveChanges();
                return RedirectToAction("GetAll");
            }
            ViewBag.Authors = _db.Authors.ToList();
            return View(department);
        }

        public IActionResult Edit(int id)
        {
            var department = _db.Departments.FirstOrDefault(x => x.Id == id);
            ViewBag.Authors = new SelectList(_db.Authors.ToList(), "Id", "Name", department?.ManagerId);
            return View(department);
        }

        [HttpPost]
        public IActionResult Update(Department departmentNew)
        {
            if (ModelState.IsValid)
            {
                _db.Departments.Update(departmentNew);
                _db.SaveChanges();
                return RedirectToAction("GetAll");
            }
            ViewBag.Authors = new SelectList(_db.Authors.ToList(), "Id", "Name", departmentNew.ManagerId);
            return View(departmentNew);
        }


        public IActionResult Delete(int id)
        {
            var department = _db.Departments
                .IgnoreQueryFilters() 
                .FirstOrDefault(x => x.Id == id);

            if (department == null)
            {
                return NotFound();
            }

            _db.Departments.Remove(department);
            _db.SaveChanges();

            return RedirectToAction("GetAll");
        }

        public IActionResult Archive(int id)
        {
            var dept = _db.Departments.FirstOrDefault(x => x.Id == id);
            if (dept != null)
            {
                dept.IsArchived = true;
                _db.Departments.Update(dept);
                _db.SaveChanges();
            }
            return RedirectToAction("Archived");
        }

        public IActionResult Archived()
        {
            var archivedDepts = _db.Departments
                .IgnoreQueryFilters()
                .Where(d => d.IsArchived)
                .ToList();
            return View(archivedDepts);
        }

        public IActionResult Restore(int id)
        {
            var dept = _db.Departments
                .IgnoreQueryFilters()
                .FirstOrDefault(d => d.Id == id);

            if (dept != null)
            {
                dept.IsArchived = false;
                _db.Departments.Update(dept);
                _db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }

    }
}

