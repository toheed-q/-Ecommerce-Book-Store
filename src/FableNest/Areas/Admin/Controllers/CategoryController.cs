
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using FableNest.DataAccess.Data;
using FableNest.Models.Models;
using Microsoft.AspNetCore.Authorization;
using FableNest.Utility;

namespace FableNest.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CategoryController : Controller
    {
        private readonly ApplicationDBContext _db; // decalare application db context 

        public CategoryController(ApplicationDBContext db) { //here we pass applicationdb to the constructor of categoryC
            _db = db;

        }
        public   IActionResult Index()
        {
             List < Category > Category = _db.Category.ToList();

            return View(Category);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category cat)
        {
            if (cat.Name == cat.DisplayOrder.ToString()) 
            {
                ModelState.AddModelError("Name", "The display order cant match with CategoryName");//adding custom error 
            }
            if (ModelState.IsValid) //this check the category model that all the constraints are good then add the data in table 
            {
                _db.Category.Add(cat);
                _db.SaveChanges();
                TempData["Message"] = "Category Added Successfully";
                return RedirectToAction("Index");/*when you add the category it redirect to */
                //Index page if in same controller dont need to mentioned if another 
                //("Index","Category||Product")
            }
            return View();
        }
       
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Category? cat = _db.Category.Find(id);
            if (cat == null)
            {
                return NotFound();
            }
            return View(cat);

        }
        [HttpPost]
        public IActionResult Edit( Category cat)
        {
            if (ModelState.IsValid) { 
                _db.Category.Update(cat);
                _db.SaveChanges();
                TempData["Message"] = "Category Updated Successfully";
                return RedirectToAction("Index");
            }


            return View();

        }


        public IActionResult Delete(int id) // we can give id or object of category 
        {
            Category cat = _db.Category.Find(id);
            if (cat == null)
            {
                return NotFound();
            }

            return View(cat);
        }


        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int id)

        {
            Category cat = _db.Category.Find(id);

            if (cat == null)
            {
                return NotFound();
            }
            _db.Remove(cat);
            _db.SaveChanges();
            TempData["Message"] = "Category Deleted Successfully";
            return RedirectToAction("Index");
        }
        

    }
}
