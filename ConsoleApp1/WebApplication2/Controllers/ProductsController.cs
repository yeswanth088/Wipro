using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly FoodDeliveryContext _context;

        public ProductsController(FoodDeliveryContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Product> p = _context.products.FromSqlRaw("exec spGetProducts").ToList();
            
            return View(p);
        }

        public IActionResult Create() {
            ViewBag.Categid = new SelectList(_context.categories, "Id", "Name");
            return View();
        
        }

        public IActionResult ProductBy(int id)
        {
            List<Product> p=_context.products.Where(e=>e.CategId==id).ToList();
            return View(p);
        }
        [HttpPost]
        public IActionResult Create(Product p) {
            if (!ModelState.IsValid)
            {
                return View(p);
            }
            else
            {
                _context.products.Add(p);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }

        public IActionResult Edit(int categid)
        {
            ViewBag.Categid = new SelectList(_context.categories, "Id", "Name");
            return View(_context.products.Find(categid));
        }
        [HttpPost]
        public IActionResult Edit(Product p) {
            _context.products.Update(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        
        }

        public IActionResult Delete(int id) { 
              return View(_context.products.Find(id));
        
        }

        [HttpPost,ActionName("Delete")]

        public IActionResult DeletePost(Product p)
        {
            _context.products.Remove(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
