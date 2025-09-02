using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OnlineShop.Models.Db;
using OnlineShop.Models.ViewModel;

namespace OnlineShop.Controllers
{
    public class CartController : Controller
    {
        // GET: CartController
        private readonly OnlineShopContext _context;
        public CartController(OnlineShopContext context)
        {
            _context = context;
        }
        public ActionResult Index()
        {
            var result = GetProductsInCart();
            return View(result);
        }

        public ActionResult ClearCart()
        {
            Response.Cookies.Delete("Cart");
            //    return RedirectToAction("/");
        return RedirectToAction("Index", "Home");
        }


        // public IActionResult UpdateCart([FromBody] CartViewModel request)
        // {
        //     var product = _context.Products.FirstOrDefault(p => p.Id == request.ProductID);
        //     if (product == null)
        //     {
        //         return NotFound();
        //     }
        //     //retrive the list of products
        //     var cartItems = GetCartItems(); // Implement this method to get the current cart items
        //     var foundProductInCart = cartItems.FirstOrDefault(ci => ci.ProductID == request.ProductID);
        //     if (foundProductInCart != null)
        //     {
        //         var newCartItem = new CartViewModel() { };
        //         newCartItem.ProductID = foundProductInCart.ProductID;
        //         newCartItem.Count = request.Count;

        //         cartItems.Add(newCartItem);

        //     }
        //     else
        //     {
        //         if (request.Count > 0)
        //         {
        //             foundProductInCart.Count = request.Count;
        //         }
        //         else
        //         {
        //             cartItems.Remove(foundProductInCart);
        //         }
        //     }
        //     var json = JsonConvert.SerializeObject(cartItems);
        //     CookieOptions options = new CookieOptions();
        //     options.Expires = DateTime.Now.AddDays(7);
        //     Response.Cookies.Append("cart", json, options);

        //     var result = cartItems.Sum(x => x.Count);

        //     return new JsonResult(result);
        // }


        public IActionResult UpdateCart([FromBody] CartViewModel request)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == request.ProductID);
            if (product == null)
                return NotFound();

            var cartItems = GetCartItems();
            var foundProductInCart = cartItems.FirstOrDefault(ci => ci.ProductID == request.ProductID);

            if (foundProductInCart != null)
            {
                // If exists, update count
                if (request.Count > 0)
                {
                    foundProductInCart.Count = request.Count;
                }
                else
                {
                    cartItems.Remove(foundProductInCart);
                }
            }
            else
            {
                // If not exists, add new
                if (request.Count > 0)
                {
                    cartItems.Add(new CartViewModel
                    {
                        ProductID = request.ProductID,
                        Count = request.Count
                    });
                }
            }

            var json = JsonConvert.SerializeObject(cartItems);
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7)
            };
            Response.Cookies.Append("Cart", json, options);

            var result = cartItems.Sum(x => x.Count);

            return new JsonResult(result); // returns integer for cart count
        }

        public List<CartViewModel> GetCartItems()
        {
            List<CartViewModel> cartItems = new List<CartViewModel>();
            var previewCartItemString = Request.Cookies["Cart"];
            if (!string.IsNullOrEmpty(previewCartItemString))
            {
                cartItems = JsonConvert.DeserializeObject<List<CartViewModel>>(previewCartItemString);
            }
            return cartItems;
        }

        public List<ProductCartViewModel> GetProductsInCart()
        {

            var cartItems = GetCartItems();
            if (!cartItems.Any())
            {
                return null;
            }
            var cartItemProductIds = cartItems.Select(x => x.ProductID).ToList();
            //load product into memory
            var products = _context.Products.Where(p => cartItemProductIds.Contains(p.Id)).ToList();

            //Create the product cart view model
            List<ProductCartViewModel> result = new List<ProductCartViewModel>();
            foreach (var item in products)
            {
                // var product = products.FirstOrDefault(p => p.Id == item.ProductID);
                // if (product != null)
                // {
                var newItem = new ProductCartViewModel
                {
                    Id = item.Id,
                    ImageName = item.ImageName,
                    Title = item.Title,
                    Price = item.Price - (item.Discount ?? 0),
                    Count = cartItems.Single(x => x.ProductID == item.Id).Count,
                    RowSumPrice = (item.Price - (item.Discount ?? 0)) * cartItems.Single(x => x.ProductID == item.Id).Count
                };
                result.Add(newItem);
                // }
            }
            return result;
        }

 
        public IActionResult SmallCart()
        {
            var result = GetProductsInCart();
            return PartialView("SmallCart", result);
        }
    }
}