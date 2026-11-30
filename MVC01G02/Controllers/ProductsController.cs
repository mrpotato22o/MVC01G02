using Microsoft.AspNetCore.Mvc;
using MVC01G02.Models;

namespace MVC01G02.Controllers
{
    public class ProductsController : Controller
    {
        //// Functions --> Methods --> Actions -> Endpoint -> Apis

        //public Product GetProductById(int id)
        //{
        //    // Logic --> Connection To DB --> To Get Data

        //    return new Product() { Id = 1, Name = "Iphone 15 Pro Max", Price = 20 };
        //}



        // BaseURL/Products/GetProductBy
        //    [HttpPost]
        //    public List<Product> GetProducts()
        //    {
        //        // Logic

        //        return new List<Product>()
        //{
        //    new Product(){Id = 1, Name = "P1", Price = 100},
        //    new Product(){Id = 2, Name = "P2", Price = 130},
        //    new Product(){Id = 3, Name = "P3", Price = 110},
        //};
        //    }

        //// BaseURL/Products/GetProductById
        //public Product GetProductById(int id)
        //{
        //    // Logic --> Connection To DB --> To Get Data
        //    return new Product() { Id = 1, Name = "Iphone 15 Pro Max", Price = 20 };
        //}




        ////BaseURL/Products/GetProductBy
        //   [HttpPost]
        //    public JsonResult GetProducts()
        //{
        //    // Logic

        //    return new JsonResult(new List<Product>()

        //     {

        //     new Product(){Id = 1, Name = "P1", Price = 100},
        //     new Product(){Id = 2, Name = "P2", Price = 130},
        //     new Product(){Id = 3, Name = "P3", Price = 110},


        //      });
        //}


        // BaseURL/Products/Index
        //[HttpGet]
        //public ViewResult Index()
        //{
        //    return new ViewResult(); // HTML Pages
        //}

        //[HttpGet] // BASEURL/Product/DownloadFile
        //public FileContentResult DownloadFile()
        //{
        //    var bytes = System.IO.File.ReadAllBytes("wwwroot/files/notes.txt");
        //    return new FileContentResult(bytes, "application/txt");
        //}


        //[HttpGet] // BASEURL/Products/RedirectToUrl
        //public RedirectResult RedirectToUrl()
        //{
        //    return new RedirectResult("https://google.com");
        //}

        //[HttpGet]
        //public RedirectToActionResult RedirectAction()
        //{
        //    return new RedirectToActionResult("RedirectToUrl", "Products", null);
        //}


        //// ActionResult
        //public IActionResult Test(int id)
        //{
        //    if (id == 1)
        //        return View();
        //    else if (id == 2)
        //        return Json(new Product() { Id = 1, Name = "Iphone 15 Pro Max", Price = 20 });
        //    else if (id == 3)
        //        return Redirect("https://facebook.com");
        //    else
        //        return View();
        //}
        // -------------------------------------------------------------------------------------------------------------------------------------
        // MVC Session02 
        public IActionResult Search(ProductFilter productFilter)
        {
            return Json(new { productFilter.Term, productFilter.Page, productFilter.MinPrice });
        }


    }
}
