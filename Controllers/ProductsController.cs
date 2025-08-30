using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineShop.Models.Db;

namespace OnlineShop.Controllers
{
    [Route("[controller]")]
    public class ProductsController : Controller
    {
        private readonly ILogger<ProductsController> _logger;
        private readonly OnlineShopContext _context;

        public ProductsController(ILogger<ProductsController> logger, OnlineShopContext context)
        {
            _logger = logger;
            _context = context;
        }

        // public IActionResult Index()
        // {
        //     List<Product> products = _context.Products.OrderByDescending(x => x.Id).ToList();
        //     return View(products);
        // }

        // [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        // public IActionResult Error()
        // {
        //     return View("Error!");
        // }
        [HttpGet("")]
        public IActionResult Index()
        {
            List<Product> products = _context.Products.OrderByDescending(x => x.Id).ToList();
            return View(products);
        }
        // public IActionResult SearchProducts(string SeacrchText)
        // {
        //     var products=_context.Products.Where(x=>
        //                     EF.Functions.Like(x.Title,"%"+SeacrchText+"%") || 
        //                     EF.Functions.Like(x.Tags,"%" + SeacrchText + "%")).
        //                     ToList();
        //     return View("Index",products);
        // }


        [HttpGet("SearchProducts")]
        public IActionResult SearchProducts(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Return all products or redirect to Index
                return RedirectToAction("Index");
            }

            var products = _context.Products
                .Where(x =>
                    EF.Functions.Like(x.Title, "%" + searchText + "%") ||
                    EF.Functions.Like(x.Tags, "%" + searchText + "%"))
                .ToList();

            return View("Index", products);
        }
        [HttpGet("ProductDetails/{id}")]
        public IActionResult ProductDetails(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            // view e 2 type a data jabe akta viewdata ar akta product jata amra view a pathi dicci
            ViewData["gallery"] = _context.ProductGaleries.Where(x=>x.ProductId==id).ToList();
            // ------------- akhon ata k nile 3 ta data controller thaka view a  jabe
            ViewData["NewProducts"]= _context.Products.Where(x=>x.Id!=id).
                                       Take(6).OrderByDescending(x=>x.Id).ToList();
            return View(product);
        }  

        [HttpGet("Error")]
        public IActionResult Error()
        {
            return View("Error");
        }
    }
}