using Microsoft.AspNetCore.Mvc;
using ProjectSMS.Data;
using ProjectSMS.Models;
using System.Linq;

namespace ProjectSMS.Controllers
{
    public class ClassesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClassesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var classes = _context.Classes.ToList();
            return View(classes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Class classModel)
        {
            if (!ModelState.IsValid)
                return View(classModel);

            _context.Classes.Add(classModel);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var classModel = _context.Classes.Find(id);
            if (classModel == null)
                return NotFound();

            return View(classModel);
        }

        [HttpPost]
        public IActionResult Edit(int id, Class classModel)
        {
            if (id != classModel.Id || !ModelState.IsValid)
                return View(classModel);

            _context.Classes.Update(classModel);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var classModel = _context.Classes.Find(id);
            if (classModel == null)
                return NotFound();

            _context.Classes.Remove(classModel);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
