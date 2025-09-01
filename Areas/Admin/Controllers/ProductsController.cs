using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Models.Db;

namespace OnlineShop.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly OnlineShopContext _context;

        public ProductsController(OnlineShopContext context)
        {
            _context = context;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }

        // GET: Admin/Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        //GET: Admin/Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Products/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,FullDesc,Price,Discount,ImageName,Quantity,Tags,VideoUrl")] Product product, IFormFile? MainImage, List<IFormFile> GalleryImages)
        {
            if (ModelState.IsValid)
            {
                //save main image
                if (MainImage != null)
                {
                    product.ImageName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(MainImage.FileName);
                    string fn;
                    fn = Directory.GetCurrentDirectory();
                    string ImagePath = Path.Combine(fn, "wwwroot", "images", "products", product.ImageName);
                    using (var stream = new FileStream(ImagePath, FileMode.Create))
                    {
                        await MainImage.CopyToAsync(stream);
                    }
                }

                //end save image

                _context.Add(product);
                await _context.SaveChangesAsync();
                //save gallery image
                if (GalleryImages != null)
                {
                    foreach (var item in GalleryImages)
                    {
                        var newGallery = new ProductGalery();
                        newGallery.ProductId = product.Id;

                        //---------------
                        newGallery.ImageName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(item.FileName);
                        string fn;
                        fn = Directory.GetCurrentDirectory();
                        string ImagePath = Path.Combine(fn, "wwwroot", "images", "products", newGallery.ImageName);
                        using (var stream = new FileStream(ImagePath, FileMode.Create))
                        {
                            await item.CopyToAsync(stream);
                        }
                        //--------------
                        _context.ProductGaleries.Add(newGallery);
                    }
                }
                await _context.SaveChangesAsync();
                //end
                // return RedirectToAction(nameof(Index));
                return RedirectToAction("Index", "Products", new { area = "Admin" });

            }
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["gallery"] = await _context.ProductGaleries.Where(x => x.ProductId == id).ToListAsync();
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,FullDesc,Price,Discount,ImageName,Quantity,Tags,VideoUrl")] Product product, IFormFile? MainImage, List<IFormFile> GalleryImages)
        // {
        //     if (id != product.Id)
        //     {
        //         return NotFound();
        //     }

        //     if (ModelState.IsValid)
        //     {
        //         try
        //         {
        //             //save image
        //             if (MainImage != null)
        //             {
        //                 string d = Directory.GetCurrentDirectory();
        //                 string fn = Path.Combine(d, "wwwroot", "images", "products", product.ImageName);

        //                 if (System.IO.File.Exists(fn))
        //                 {
        //                     System.IO.File.Delete(fn);
        //                 }
        //                 using (var stream = new FileStream(fn, FileMode.Create))
        //                 {
        //                    await MainImage.CopyToAsync(stream);
        //                 }
        //             }
        //             //-------------
        //             if (GalleryImages != null)
        //             {
        //                 foreach (var item in GalleryImages)
        //                 {
        //                     var imageName = Guid.NewGuid() + Path.GetExtension(item.FileName);
        //                     //-------------------------------
        //                     string d = Directory.GetCurrentDirectory();
        //                     string fn = d + "\\wwwroot\\images\\products\\" + imageName;
        //                     //--------------------
        //                     using (var stream = new FileStream(fn, FileMode.Create))
        //                     {
        //                         item.CopyTo(stream);
        //                     }
        //                     //-------------
        //                     var galleryItem = new ProductGalery();
        //                     galleryItem.ImageName = imageName;
        //                     galleryItem.ProductId = product.Id;
        //                     //-------------
        //                     _context.ProductGaleries.Add(galleryItem); 
        //                 }
        //             }

        //             _context.Update(product);
        //             await _context.SaveChangesAsync();
        //         }
        //         catch (DbUpdateConcurrencyException)
        //         {
        //             if (!ProductExists(product.Id))
        //             {
        //                 return NotFound();
        //             }
        //             else
        //             {
        //                 throw;
        //             }
        //         }
        //         return RedirectToAction(nameof(Index));
        //     }
        //     return View(product);
        // }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,FullDesc,Price,Discount,Quantity,Tags,VideoUrl")] Product product, IFormFile? MainImage, List<IFormFile>? GalleryImages)
        {
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Update fields
                    existingProduct.Title = product.Title;
                    existingProduct.Description = product.Description;
                    existingProduct.FullDesc = product.FullDesc;
                    existingProduct.Price = product.Price;
                    existingProduct.Discount = product.Discount;
                    existingProduct.Quantity = product.Quantity;
                    existingProduct.Tags = product.Tags;
                    existingProduct.VideoUrl = product.VideoUrl;

                    // Update Main Image
                    if (MainImage != null)
                    {
                        // Delete old image
                        string oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", existingProduct.ImageName);
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }

                        // Save new image
                        var newImageName = Guid.NewGuid().ToString() + Path.GetExtension(MainImage.FileName);
                        var newImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", newImageName);
                        using (var stream = new FileStream(newImagePath, FileMode.Create))
                        {
                            await MainImage.CopyToAsync(stream);
                        }
                        existingProduct.ImageName = newImageName;
                    }

                    // Add new gallery images
                    if (GalleryImages != null && GalleryImages.Any())
                    {
                        foreach (var item in GalleryImages)
                        {
                            var imageName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);
                            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", imageName);
                            using (var stream = new FileStream(imagePath, FileMode.Create))
                            {
                                await item.CopyToAsync(stream);
                            }
                            _context.ProductGaleries.Add(new ProductGalery
                            {
                                ProductId = existingProduct.Id,
                                ImageName = imageName
                            });
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                // return RedirectToAction(nameof(Index));
                return RedirectToAction("Index", "Products", new { area = "Admin" });

            }
            return View(product);
        }


        // delete product gallery image
        // public IActionResult DeleteGalleryImage(int id)
        // {
        //     var galleryImage = _context.ProductGaleries.Find(id);
        //     if (galleryImage != null)
        //     {
        //         _context.ProductGaleries.Remove(galleryImage);
        //         _context.SaveChanges();
        //     }
        //     return RedirectToAction(nameof(Edit), new { id = galleryImage.ProductId });
        // }
        public IActionResult DeleteGalleryImage(int id)
        {
            var galleryImage = _context.ProductGaleries.Find(id);
            if (galleryImage == null)
            {
                return NotFound();
            }
            var d = Directory.GetCurrentDirectory();
            var fn = Path.Combine(d, "wwwroot", "images", "products", galleryImage.ImageName);
            if (System.IO.File.Exists(fn))
            {
                System.IO.File.Delete(fn);
            }

            _context.Remove(galleryImage);
            _context.SaveChanges();
            return RedirectToAction(nameof(Edit), new { id = galleryImage.ProductId });
        }

        // GET: Admin/Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }


        // // POST: Admin/Products/Delete/5
        // [HttpPost, ActionName("Delete")]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> DeleteConfirmed(int id)
        // {
        //     var product = await _context.Products.FindAsync(id);
        //     if (product != null)
        //     {
        //         //----------delete image---------
        //         string d = Directory.GetCurrentDirectory();
        //         string fn = d + "\\wwwroot\\images\\products\\";
        //         //-------------delete main image-------------
        //         string mainImagePath = fn + product.ImageName;
        //         if (System.IO.File.Exists(fn))
        //         {
        //             System.IO.File.Delete(fn);
        //         }
        //         //--------------delete Gallery image
        //         var galleries=_context.ProductGaleries.Where(x=>x.ProductId==id).ToList();
        //         if(galleries!=null)
        //         {
        //             foreach (var item in galleries)
        //             {
        //                 string galleryImagePath = fn + item.ImageName;
        //                 if (System.IO.File.Exists(galleryImagePath))
        //                 {
        //                     System.IO.File.Delete(galleryImagePath);
        //                 }
        //             }
        //             _context.ProductGaleries.RemoveRange(galleries);
        //         }
        //         _context.Products.Remove(product);
        //     }

        //     await _context.SaveChangesAsync();
        //     return RedirectToAction(nameof(Index));
        // }
        // POST: Admin/Products/Delete/5
    
    
    
    
    
        // [HttpPost, ActionName("Delete")]
        // [ValidateAntiForgeryToken]
        // public async Task<IActionResult> DeleteConfirmed(int id)
        // {
        //     var product = await _context.Products.FindAsync(id);
        //     if (product != null)
        //     {
        //         //----------delete image---------
        //         string d = Directory.GetCurrentDirectory();
        //         string fn = Path.Combine(d, "wwwroot", "images", "products");

        //         //-------------delete main image-------------
        //         string mainImagePath = Path.Combine(fn, product.ImageName);
        //         if (System.IO.File.Exists(mainImagePath))
        //         {
        //             System.IO.File.Delete(mainImagePath);
        //         }

        //         //--------------delete Gallery image-------------
        //         var galleries = _context.ProductGaleries.Where(x => x.ProductId == id).ToList();
        //         if (galleries != null && galleries.Count > 0)
        //         {
        //             foreach (var item in galleries)
        //             {
        //                 string galleryImagePath = Path.Combine(fn, item.ImageName);
        //                 if (System.IO.File.Exists(galleryImagePath))
        //                 {
        //                     System.IO.File.Delete(galleryImagePath);
        //                 }
        //             }
        //             _context.ProductGaleries.RemoveRange(galleries);
        //         }

        //         _ = _context.Products.Remove(product);
        //     }

        //     await _context.SaveChangesAsync();
        //     return RedirectToAction(nameof(Index));
        // }

[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var product = await _context.Products.FindAsync(id);
    if (product != null)
    {
        // Base images folder inside wwwroot
        string wwwRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        string productsFolder = Path.Combine(wwwRoot, "images", "products");

        // Delete main image if exists
        if (!string.IsNullOrEmpty(product.ImageName))
        {
            string mainImagePath = Path.Combine(productsFolder, product.ImageName);
            if (System.IO.File.Exists(mainImagePath))
            {
                System.IO.File.Delete(mainImagePath);
            }
        }

        // Delete gallery images if exist
        var galleries = _context.ProductGaleries.Where(x => x.ProductId == id).ToList();
        if (galleries != null && galleries.Count > 0)
        {
            foreach (var item in galleries)
            {
                if (!string.IsNullOrEmpty(item.ImageName))
                {
                    string galleryImagePath = Path.Combine(productsFolder, item.ImageName);
                    if (System.IO.File.Exists(galleryImagePath))
                    {
                        System.IO.File.Delete(galleryImagePath);
                    }
                }
            }
            _context.ProductGaleries.RemoveRange(galleries);
        }

        _context.Products.Remove(product);
    }

    await _context.SaveChangesAsync();

    // Redirect stays inside Admin area
    return RedirectToAction("Index", "Products", new { area = "Admin" });
}

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
