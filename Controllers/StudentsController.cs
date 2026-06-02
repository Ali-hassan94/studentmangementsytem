using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectSMS.Data;
using ProjectSMS.Models;
using System.Linq;

namespace ProjectSMS.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public ViewResult Index()
        {
            var students = _context.Students.Include(s => s.Class).ToList();
            return View(students);
        }

        public ViewResult Create()
        {
            ViewData["Classes"] = new SelectList(_context.Classes, "Id", "Name");
            return View();
        }

        [HttpPost]
        public RedirectToActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Create");
            }

            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ViewResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return View("NotFound");
            }

            ViewData["Classes"] = new SelectList(_context.Classes, "Id", "Name", student.ClassId);
            return View(student);
        }

        [HttpPost]
        public RedirectToActionResult Edit(int id, Student student)
        {
            if (id != student.Id || !ModelState.IsValid)
            {
                return RedirectToAction("Edit", new { id });
            }

            _context.Update(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public RedirectToActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
