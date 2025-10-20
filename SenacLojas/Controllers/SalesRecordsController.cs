using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SenacLojas.Data;
using SenacLojas.Models;

namespace SenacLojas.Controllers
{
    public class SalesRecordsController : Controller
    {
        private readonly SenacLojasContext _context;

        public SalesRecordsController(SenacLojasContext context)
        {
            _context = context;
        }

        // GET: SalesRecords
        public async Task<IActionResult> Index()
        {
            var senacLojasContext = _context.SalesRecords.Include(s => s.Seller);
            return View(await senacLojasContext.ToListAsync());
        }

        // GET: SalesRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.SalesRecords == null)
            {
                return NotFound();
            }

            var salesRecords = await _context.SalesRecords
                .Include(s => s.Seller)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (salesRecords == null)
            {
                return NotFound();
            }

            return View(salesRecords);
        }

        // GET: SalesRecords/Create
        public IActionResult Create()
        {
            ViewData["SellerId"] = new SelectList(_context.Seller, "Id", "Name");
            return View();
        }

        // POST: SalesRecords/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Date,Price,Status,SellerId")] SalesRecords salesRecords)
        {
           /* if (ModelState.IsValid)
            */{
                _context.Add(salesRecords);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SellerId"] = new SelectList(_context.Seller, "Id", "Name", salesRecords.SellerId);
            return View(salesRecords);
        }

        // GET: SalesRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.SalesRecords == null)
            {
                return NotFound();
            }

            var salesRecords = await _context.SalesRecords.FindAsync(id);
            if (salesRecords == null)
            {
                return NotFound();
            }
            ViewData["SellerId"] = new SelectList(_context.Seller, "Id", "Name", salesRecords.SellerId);
            return View(salesRecords);
        }

        // POST: SalesRecords/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Date,Price,Status,SellerId")] SalesRecords salesRecords)
        {
            if (id != salesRecords.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(salesRecords);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SalesRecordsExists(salesRecords.Id))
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
            ViewData["SellerId"] = new SelectList(_context.Seller, "Id", "Name", salesRecords.SellerId);
            return View(salesRecords);
        }

        // GET: SalesRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.SalesRecords == null)
            {
                return NotFound();
            }

            var salesRecords = await _context.SalesRecords
                .Include(s => s.Seller)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (salesRecords == null)
            {
                return NotFound();
            }

            return View(salesRecords);
        }

        // POST: SalesRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.SalesRecords == null)
            {
                return Problem("Entity set 'SenacLojasContext.SalesRecords'  is null.");
            }
            var salesRecords = await _context.SalesRecords.FindAsync(id);
            if (salesRecords != null)
            {
                _context.SalesRecords.Remove(salesRecords);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SalesRecordsExists(int id)
        {
          return (_context.SalesRecords?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
