using Bilet1.DAL;
using Bilet1.Models;
using Bilet1.Utilities.Image;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public ProductController(AppDbContext db,IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products=await _db.Products
                .Include(p=>p.Category)
                .ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories=await _db.Categories.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if (!ModelState.IsValid) return View();  
            if (!product.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
            }
            if (!(product.ImageFile.Length < 2 * 1024 * 1024))
            {
                ModelState.AddModelError("ImageFile", "Image file must be maximum 2 MB");
            }
            product.ImageUrl = product.ImageFile.SaveImage("uploads/products", _env);

            Product newproduct = new Product
            {
                Name = product.Name,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
            };
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            Product product = await _db.Products.FindAsync(id);
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Product product)
        {
            Product oldproduct = await _db.Products.FindAsync(product.Id);
            oldproduct.Name = product.Name;
            if (product.ImageFile != null)
            {
                oldproduct.ImageUrl = product.ImageFile.SaveImage("uploads/products", _env);
            }
            oldproduct.CategoryId = product.CategoryId;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
