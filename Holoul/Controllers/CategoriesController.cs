using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Holoul.Models;
using Microsoft.AspNetCore.Hosting;
using Holoul.ViewModel;

namespace Holoul.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly HoloulContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CategoriesController(HoloulContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            return View(await _context.Categorys.ToListAsync());
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categorys
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                // إنشاء كائن Category جديد
                var category = new Category
                {
                    CategoryName = model.CategoryName,
                    Description = model.Description
                };

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    // هنا معالج رفع الصورة الجديدة وحفظ المسار في category.CategoryImage
                    var fileName = Guid.NewGuid().ToString() + Path.GetFileName(model.ImageFile.FileName); // اسم ملف فريد
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "img/categories", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }
                    category.CategoryImage = "/img/categories/" + fileName;
                }
                else
                {
                    // إذا لم يتم رفع صورة، ضع صورة افتراضية
                    category.CategoryImage = "/img/categories/default.png"; // أو قيمة فارغة حسب الرغبة
                }

                _context.Add(category); // Use _context.Categories.Add
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var category = await _context.Categorys.FindAsync(id);
            if (category == null)
                return NotFound();

            var vm = new CategoryEditViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                ExistingImageUrl = category.CategoryImage
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var category = await _context.Categorys.FindAsync(model.CategoryId);
                if (category == null)
                    return NotFound();

                category.CategoryName = model.CategoryName;
                category.Description = model.Description;

                if (model.ImageFile != null && model.ImageFile.Length > 0)
                {
                    // هنا معالج رفع الصورة الجديدة وحفظ المسار في category.CategoryImage
                    var fileName = Path.GetFileName(model.ImageFile.FileName);
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "img/categories", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(stream);
                    }
                    category.CategoryImage = "/img/categories/" + fileName;
                }
                else
                {
                    // لم يتم رفع صورة جديدة، احتفظ بالصورة القديمة
                    category.CategoryImage = model.ExistingImageUrl;
                }

                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.CategoryId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }




        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categorys
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categorys.FindAsync(id);
            if (category != null)
            {
                _context.Categorys.Remove(category);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Categorys.Any(e => e.CategoryId == id);
        }
    }
}
