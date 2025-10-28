using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Holoul.Models;

namespace Holoul.Controllers
{
    public class AisolutionsController : Controller
    {
        private readonly HoloulContext _context;

        public AisolutionsController(HoloulContext context)
        {
            _context = context;
        }

        // GET: Aisolutions
        public async Task<IActionResult> Index()
        {
            var holoulContext = _context.Aisolutions.Include(a => a.Catigory);
            return View(await holoulContext.ToListAsync());
        }

        // GET: Aisolutions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aisolution = await _context.Aisolutions
                .Include(a => a.Catigory)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aisolution == null)
            {
                return NotFound();
            }

            return View(aisolution);
        }

        // GET: Aisolutions/Create
        public IActionResult Create()
        {
            ViewData["CatigoryId"] = new SelectList(_context.Categorys, "CategoryId", "CategoryName");
            return View();
        }

        // POST: Aisolutions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Promot,Text,YouTubeVideoUrl,CatigoryId,IsAccept,IsSolve,Date")] Aisolution aisolution)
        {
            if (ModelState.IsValid)
            {
                _context.Add(aisolution);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CatigoryId"] = new SelectList(_context.Categorys, "CategoryId", "CategoryName", aisolution.CatigoryId);
            return View(aisolution);
        }

        // GET: Aisolutions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aisolution = await _context.Aisolutions.FindAsync(id);
            if (aisolution == null)
            {
                return NotFound();
            }
            ViewData["CatigoryId"] = new SelectList(_context.Categorys, "CategoryId", "CategoryName", aisolution.CatigoryId);
            return View(aisolution);
        }

        // POST: Aisolutions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Promot,Text,YouTubeVideoUrl,CatigoryId,IsAccept,IsSolve,Date")] Aisolution aisolution)
        {
            if (id != aisolution.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(aisolution);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AisolutionExists(aisolution.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CatigoryId"] = new SelectList(_context.Categorys, "CategoryId", "CategoryName", aisolution.CatigoryId);
            return View(aisolution);
        }

        // GET: Aisolutions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aisolution = await _context.Aisolutions
                .Include(a => a.Catigory)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aisolution == null)
            {
                return NotFound();
            }

            return View(aisolution);
        }

        // POST: Aisolutions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aisolution = await _context.Aisolutions.FindAsync(id);
            if (aisolution != null)
            {
                _context.Aisolutions.Remove(aisolution);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AisolutionExists(int id)
        {
            return _context.Aisolutions.Any(e => e.Id == id);
        }
    }
}
