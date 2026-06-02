using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectSMS.Data;
using ProjectSMS.Models;
using System.Linq;

namespace ProjectSMS.Controllers
{
    public class LecturesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LecturesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public ViewResult Index()
        {
            var lectures = _context.Lectures.Include(l => l.Class).ToList();
            return View(lectures);
        }

        public ViewResult Create()
        {
            ViewBag.Classes = new SelectList(_context.Classes, "Id", "Name");
            return View();
        }

        [HttpPost]
        public RedirectToActionResult Create(Lecture lecture)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("Create");

            _context.Lectures.Add(lecture);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ViewResult Edit(int id)
        {
            var lecture = _context.Lectures.Find(id);
            if (lecture == null) return View("NotFound");

            ViewBag.Classes = new SelectList(_context.Classes, "Id", "Name", lecture.ClassId);
            return View(lecture);
        }

        [HttpPost]
        public RedirectToActionResult Edit(int id, Lecture lecture)
        {
            if (id != lecture.Id || !ModelState.IsValid)
                return RedirectToAction("Edit", new { id });

            _context.Update(lecture);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public RedirectToActionResult Delete(int id)
        {
            var lecture = _context.Lectures.Find(id);
            if (lecture != null)
            {
                _context.Lectures.Remove(lecture);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
