using CrudUsingRepositoryPatern.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudUsingRepositoryPatern.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository repo;

        public ProductController()
        {
            repo = new ProductRepository();  
        }
        public IActionResult Index()
        {
            return View(repo.GetAll());
        }
        public IActionResult Details(int id)
        {
            return View(repo.GetById(id));
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product pro)
        {
            repo.Add(pro);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            return View(repo.GetById(id));
        }
        [HttpPost]
        public IActionResult Edit(Product pro)
        {
            repo.Update(pro);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            return View(repo.GetById(id));
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            repo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
