using FableNest.DataAccess.Data;
using FableNest.Models.Models;
using FableNest.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FableNest.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductController : Controller
    {
        private readonly ApplicationDBContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment; // for using image form wwroot
        public ProductController(ApplicationDBContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            List<Product> prod = _db.Product
                               .Include(p => p.Cat)
                               .ToList();


            return View(prod);
        }
         public IActionResult Create()
        {
            IEnumerable<SelectListItem> CategoryList = _db.Category
     .Select(u => new SelectListItem
     {
         Text = u.Name,
         Value = u.CategoryId.ToString()
     })
     .ToList();

            ViewBag.CategoryList = CategoryList;    

            return View();

        }
        [HttpPost]
        public IActionResult Create(Product prod ,IFormFile? file)  
        {
            if (ModelState.IsValid)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                if (file != null) { 
                    
                string fileName= Guid.NewGuid().ToString()+ Path.GetExtension(file.FileName);
                    string productPath = Path.Combine(wwwRootPath, @"images\product");
                    using (var fileStream = new FileStream(Path.Combine(productPath, fileName), FileMode.Create)) {
                        file.CopyTo(fileStream);
                            }
                    prod.ImageUrl = @"/images/product/" + fileName;

                }
                _db.Product.Add(prod);
                _db.SaveChanges();
                TempData["Message"] = "Product added successfully";
                return RedirectToAction("Index");
              
            }
            ViewBag.CategoryList = _db.Category
       .Select(u => new SelectListItem
       {
           Text = u.Name,
           Value = u.CategoryId.ToString()
       })
       .ToList();
            return View();

        }

        public IActionResult Edit(int id)
        {
            if (id == null || id==0)
            {
                return NotFound();
            }
            Product? prod = _db.Product.Find(id);
            if (prod == null)
            {
                return NotFound();
            }
            ViewBag.CategoryList = _db.Category
      .Select(u => new SelectListItem
      {
          Text = u.Name,
          Value = u.CategoryId.ToString()
      })
      .ToList();
            return View(prod);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product prod, IFormFile? file)
        {
            if (ModelState.IsValid)
            {
                if (file != null && file.Length > 0)
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    
                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(prod.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwRootPath, prod.ImageUrl.TrimStart('/').Replace("/", "\\"));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // Upload new image
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string productPath = Path.Combine(wwwRootPath, "images", "product");
                    
                    // Ensure directory exists
                    if (!Directory.Exists(productPath))
                    {
                        Directory.CreateDirectory(productPath);
                    }

                    string filePath = Path.Combine(productPath, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                    prod.ImageUrl = $"/images/product/{fileName}";
                }
                else if (string.IsNullOrEmpty(prod.ImageUrl))
                {
                    // If no new image is uploaded and no existing image, keep the current image
                    var existingProduct = _db.Product.AsNoTracking().FirstOrDefault(p => p.ProductId == prod.ProductId);
                    if (existingProduct != null)
                    {
                        prod.ImageUrl = existingProduct.ImageUrl;
                    }
                }

                _db.Product.Update(prod);
                _db.SaveChanges();
                TempData["success"] = "Product updated successfully";
                return RedirectToAction("Index");
            }

            // If we got this far, something failed, redisplay form
            ViewBag.CategoryList = _db.Category
                .Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.CategoryId.ToString()
                })
                .ToList();
            return View(prod);
        }


        public IActionResult Delete(int id) // we can give id or object of product
        {
            Product prod = _db.Product.Find(id);
            if (prod == null)
            {
                return NotFound();
            }

            return View(prod);
        }


        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int id)

        {
            Product? prod = _db.Product.Find(id);

            if (prod == null)
            {
                return NotFound();
            }
            else { 
                _db.Remove(prod);
            _db.SaveChanges();
            TempData["Message"] = "Product Deleted Successfully";
            return RedirectToAction("Index");
            }
        }


    }
}
