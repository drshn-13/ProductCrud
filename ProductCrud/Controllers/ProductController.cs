using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductCrud.Models;

namespace ProductCrud.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly Data.ApplicationDbContext _context;
        public ProductController(Data.ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles="Admin,SuperAdmin,User")]
        public IActionResult list()
        {
            var data = _context.Product.ToList();

            return View(data);
        }
        [Authorize (Roles= "Admin")]
        [HttpPost]
        public IActionResult Save(Products model)
        {
            Products zz = new Products
            {
                ProductName=model.ProductName,
                ProductDes=model.ProductDes,
                ProductPrice=model.ProductPrice,
                PakDate=model.PakDate,
                ExpDate=model.ExpDate,
            };
            _context.Product.Add(zz);
            _context.SaveChanges();
            return Json(new
            {
                success = true,
                message = "saved"
            });
        }
        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult GetProduct(int id)
        {
            var data = _context.Product.Find(id);

            return Json(data);
        }
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        public IActionResult Update(Products model)
        {
            try
            {

            }
            catch (Exception)
            {

                throw;
            }
            var data = _context.Product.Where(x => x.ProductID == model.ProductID).FirstOrDefault();
            if (data !=null)
            {
                data.ProductName = model.ProductName;
                data.ProductDes = model.ProductDes;
                data.ProductPrice = model.ProductPrice;
                data.PakDate = model.PakDate;
                data.ExpDate = model.ExpDate;
            }
            _context.Product.Update(data);
            _context.SaveChanges();
            return Json(new
            {
                success = true,
                Message = "updated"
            });

        }
        [Authorize(Roles = "Admin")]
        public IActionResult delete(int id)
        {
            var data = _context.Product.Find(id);
            _context.Product.Remove(data);
            _context.SaveChanges();
            return Json(new
            {
                success = true,
                Message = "deleted"
            });
        }
    }
}
