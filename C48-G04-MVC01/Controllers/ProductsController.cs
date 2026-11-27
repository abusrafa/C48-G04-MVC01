using C48_G04_MVC01.Models;
using Microsoft.AspNetCore.Mvc;

namespace C48_G04_MVC01.Controllers
{

    [Route("Test")]
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        #region Action And ActionResult

        #region GetProducts

        [HttpGet]
        public JsonResult GetProduct()
        {
            var Products = new List<Product>()
            {
                new Product { Id = 1, Name = "Product 1" },
                new Product { Id = 2, Name = "Product 2" },
                new Product { Id = 3, Name = "Product 3" }
            };
            return Json(Products);
        }

        #endregion 

        #region GetProductById


        [HttpGet]

        public IActionResult GetProductById(int Id)
        {
            if (Id < 0)
                return BadRequest();

            else if (Id == 0)
                return RedirectToAction(nameof(Index));

            else if (Id < 10)
                return NotFound();

            else
                return Json(new Product() { Id = Id, Name = "Laptop" });
        }
        #endregion

        #region RedirectAction

        [HttpGet]

        public IActionResult RedirectAction()
        {
            return Redirect("https://drive.google.com/drive/folders/1bABDEyWMMWXhnqG36lfsqqQrnTXktAia");
        }

        #endregion

        #region FileAction

        [HttpGet]
        public IActionResult FileAction()
        {
            byte[] FileBytes = System.IO.File.ReadAllBytes("wwwroot/Files/Route.png");
            return File(FileBytes, "application/png", "Route.png");
        }

        #endregion

        #endregion


        #region Routing
        #region json

        [HttpGet("json")]

        public IActionResult JsonAction()
        {
            return Json("Hello From JSON Action");
        }

        #endregion

        #region GetProductByCode

        [HttpGet("ProductCode/{code:int}")]

        public IActionResult GetProductByCode(int code)
        {
            return Json(new Product { Id = code, Name = "Product01" });
        }

        #endregion

        #endregion


        #region Model Binding

        #region Search

        [HttpGet]
        public IActionResult Search(ProductFilter filter)
        {
            return View();
        }

        #endregion

        #region

        [HttpGet]
        public IActionResult GetById([FromQuery]int id , [FromQuery(Name = "id2")]int otherId)
        {
            return Json(new { source =  "Query", id, otherId });
        }

        #endregion

        #endregion




    }
}
