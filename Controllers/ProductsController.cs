using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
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


        [HttpGet("")]
        public IActionResult Index()
        {
            List<Product> products = _context.Products.OrderByDescending(x => x.Id).ToList();
            return View(products);
        }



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
            ViewData["gallery"] = _context.ProductGaleries.Where(x => x.ProductId == id).ToList();
            // ------------- akhon ata k nile 3 ta data controller thaka view a  jabe
            ViewData["NewProducts"] = _context.Products.Where(x => x.Id != id).
                                       Take(6).OrderByDescending(x => x.Id).ToList();
            // -------now 4 data will be pass
            ViewData["comments"] = _context.Comments.Where(x => x.ProductId == id).
                                      OrderByDescending(x => x.Id).ToList();
            return View(product);
        }


 
       
        [HttpPost("AddComment")]
        public IActionResult AddComment(string name, string email, string commentText, int productId)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(commentText))
            {
                TempData["ErrorMessage"] = "All fields are required.";
                return RedirectToAction("ProductDetails", new { id = productId });
            }

            // Validate email format (supports modern TLDs)
            Regex regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!regex.IsMatch(email))
            {
                TempData["ErrorMessage"] = "Invalid email format.";
                return RedirectToAction("ProductDetails", new { id = productId });
            }

            // Save comment
            var comment = new Comment
            {
                Name = name.Trim(),
                Email = email.Trim(),
                CommentText = commentText.Trim(),
                ProductId = productId,
                CreateDate = DateTime.Now
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Your comment has been submitted successfully.";

            return RedirectToAction("ProductDetails", new { id = productId });
        }


        [HttpGet("Error")]
        public IActionResult Error()
        {
            return View("Error");
        }
    }
}