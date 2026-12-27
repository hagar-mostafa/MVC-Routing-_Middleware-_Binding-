using Microsoft.AspNetCore.Mvc;
using MVC1_part2.Models;

[Route("Product")]
public class ProductController : Controller
{
    [HttpGet]
    // GetBase URL / Product / Search => id = 0 intialy
    // GetBase URL / Product / Search => id = 10 binding from rout
    // if u  send more than one so make fromQuery
    //    public IActionResult Search ([FromQuery]int id , string name)
    //  GetBase URL / Product / Search ?id = 20 & name=Hager
    //? is mandatory with  FromQuery
    // if u don't write FromQuery and put the url correct it success
    // rule : when parameters too much so make class and pass the object only 

    //     // GetBase URL / Product / Search ?Term = lap & MinPrice = 50000 & page = 3 

    //So we can define binding as Model Binding is the process of mapping data from an HTTP request to action method parameters or model properties automatically.
    public IActionResult Search (ProductFilter Filter)
    {
        return View();
    }

    [HttpGet("index")]                  // /Product/index
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("products")]               // /hamada/products
    public IActionResult GetProducts()
    {
        var products = new List<Product>
        {
            new Product { ID = 1, Name = "product1" },
            new Product { ID = 2, Name = "product2" }
        };
        return Json(products);
    }

    [HttpGet("{id:int}")]               // /hamada/5  (id is mandatory)
    public IActionResult GetProductByID(int id)
    {
        if (id < 0) return BadRequest();
        if (id == 0) return RedirectToAction(nameof(Index));
        if (id == 10) return NotFound();
        return Json(new Product { ID = id, Name = "Laptop" });
    }

    [HttpGet("ProductCode/{code:int}")] // /hamada/ProductCode/11
    public IActionResult GetProductsByCode(int code)
    {
        return Json(new Product { ID = code, Name = "Laptop" });
    }
}