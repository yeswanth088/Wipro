using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly FoodDeliveryContext _context;

        public CategoriesController(FoodDeliveryContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Category> categories=_context.categories.ToList();
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Create(Category c)
        {
            _context.categories.Add(c);
            _context.SaveChanges();
            return RedirectToAction("Index");
            
        }

        public IActionResult Edit(int id) {
           return View(_context.categories.Find(id));
        }
        [HttpPost]
        public IActionResult Edit(Category c)
        {
           _context.categories.Update(c);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id) {
            return View(_context.categories.Find(id));
        }

        [HttpPost,ActionName("Delete")]
        public IActionResult DeletePost(Category c)
        {
            _context.categories.Remove(c);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


    }
}
