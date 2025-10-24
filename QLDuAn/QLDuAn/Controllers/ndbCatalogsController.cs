using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ndb_231230716_de02.Entities;
using ndb_231230716_de02.Models;

namespace ndb_231230716_de02.Controllers
{
    public class ndbCatalogsController : Controller
    {
        private readonly AppDbContext _context;

        public ndbCatalogsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: ndbCatalogs
        public async Task<IActionResult> Index()
        {
            return View(await _context.catalog.ToListAsync());
        }

        // GET: ndbCatalogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ndbCatalog = await _context.catalog
                .FirstOrDefaultAsync(m => m.NdbId == id);
            if (ndbCatalog == null)
            {
                return NotFound();
            }

            return View(ndbCatalog);
        }

        // GET: ndbCatalogs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ndbCatalogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NdbId,NdbCateName,NdbCatePrice,NdbCateQty,NdbPicture,NdbCateActive")] ndbCatalog ndbCatalog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ndbCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ndbCatalog);
        }

        // GET: ndbCatalogs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ndbCatalog = await _context.catalog.FindAsync(id);
            if (ndbCatalog == null)
            {
                return NotFound();
            }
            return View(ndbCatalog);
        }

        // POST: ndbCatalogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NdbId,NdbCateName,NdbCatePrice,NdbCateQty,NdbPicture,NdbCateActive")] ndbCatalog ndbCatalog)
        {
            if (id != ndbCatalog.NdbId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ndbCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ndbCatalogExists(ndbCatalog.NdbId))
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
            return View(ndbCatalog);
        }

        // GET: ndbCatalogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ndbCatalog = await _context.catalog
                .FirstOrDefaultAsync(m => m.NdbId == id);
            if (ndbCatalog == null)
            {
                return NotFound();
            }

            return View(ndbCatalog);
        }

        // POST: ndbCatalogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ndbCatalog = await _context.catalog.FindAsync(id);
            if (ndbCatalog != null)
            {
                _context.catalog.Remove(ndbCatalog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ndbCatalogExists(int id)
        {
            return _context.catalog.Any(e => e.NdbId == id);
        }
    }
}
