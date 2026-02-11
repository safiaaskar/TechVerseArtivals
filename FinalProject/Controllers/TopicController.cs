using FinalProject.Models.DBContext;
using FinalProject.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class TopicController : Controller
    {
        ArticleContext _db = new ArticleContext();

        public IActionResult GetAll()
        {
            var topics = _db.Topics.ToList();
            return View(topics);
        }

        public IActionResult GetById(int id)
        {
            var topic = _db.Topics.FirstOrDefault(x => x.Id == id);
            return View(topic);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = _db.Departments.ToList(); 
            return View();
        }

        [HttpPost]
        public IActionResult Create(Topic topic)
        {
            if (ModelState.IsValid)
            {
                _db.Topics.Add(topic);
                _db.SaveChanges();
                return RedirectToAction("GetAll");
            }

            ViewBag.Departments = _db.Departments.ToList();
            return View(topic);
        }

        public IActionResult Edit(int id)
        {
            var topic = _db.Topics.FirstOrDefault(x => x.Id == id);

            if (topic == null)
            {
                return NotFound();
            }

            var departments = _db.Departments.ToList() ?? new List<Department>();
            ViewBag.Departments = new SelectList(departments, "Id", "Name", topic.DepartmentId);

            return View(topic);
        }

        [HttpPost]
        public IActionResult Update(Topic topicNew)
        {
            if (!ModelState.IsValid)
            {
                var departments = _db.Departments.ToList() ?? new List<Department>();
                ViewBag.Departments = new SelectList(departments, "Id", "Name", topicNew?.DepartmentId);
                return View(topicNew);
            }

            _db.Topics.Update(topicNew);
            _db.SaveChanges();
            return RedirectToAction("GetAll");
        }


        public IActionResult Delete(int id)
        {
            var topic = _db.Topics
                .IgnoreQueryFilters()
                .FirstOrDefault(x => x.Id == id);

            if (topic == null)
            {
                return NotFound();
            }
            _db.Topics.Remove(topic);
            _db.SaveChanges();

            return RedirectToAction("GetAll");
        }

        public IActionResult Archive(int id)
        {
            var topic = _db.Topics.FirstOrDefault(x => x.Id == id);
            if (topic != null)
            {
                topic.IsArchived = true;
                _db.Topics.Update(topic);
                _db.SaveChanges();
            }
            return RedirectToAction("Archived");
        }

        public IActionResult Archived()
        {
            var archivedTopics = _db.Topics
                .IgnoreQueryFilters()
                .Where(t => t.IsArchived)
                .ToList();
            return View(archivedTopics);
        }

        public IActionResult Restore(int id)
        {
            var topic = _db.Topics
                .IgnoreQueryFilters()
                .FirstOrDefault(t => t.Id == id);

            if (topic != null)
            {
                topic.IsArchived = false;
                _db.Topics.Update(topic);
                _db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }

    }
}
