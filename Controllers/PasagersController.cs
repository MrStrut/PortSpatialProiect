using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PortSpatialProiect.Data;
using PortSpatialProiect.Models;

namespace PortSpatialProiect.Controllers
{
    public class PasagersController : Controller
    {
        private readonly PortSpatialContext _context;

        public PasagersController(PortSpatialContext context)
        {
            _context = context;
        }

        // GET: Pasagers
        public async Task<IActionResult> Index()
        {
            var portSpatialContext = _context.Pasageri.Include(p => p.Misiune);
            return View(await portSpatialContext.ToListAsync());
        }

        // GET: Pasagers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pasager = await _context.Pasageri
                .Include(p => p.Misiune)
                .FirstOrDefaultAsync(m => m.PasagerId == id);
            if (pasager == null)
            {
                return NotFound();
            }

            return View(pasager);
        }

        // GET: Pasagers/Create
        public IActionResult Create()
        {
            ViewData["MisiuneId"] = new SelectList(_context.Misiuni, "MisiuneId", "Destinatie");
            return View();
        }

        // POST: Pasagers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PasagerId,Nume,IdentificareGalactica,AsistentaMedicala,MisiuneId")] Pasager pasager)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pasager);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MisiuneId"] = new SelectList(_context.Misiuni, "MisiuneId", "Destinatie", pasager.MisiuneId);
            return View(pasager);
        }

        // GET: Pasagers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pasager = await _context.Pasageri.FindAsync(id);
            if (pasager == null)
            {
                return NotFound();
            }
            ViewData["MisiuneId"] = new SelectList(_context.Misiuni, "MisiuneId", "Destinatie", pasager.MisiuneId);
            return View(pasager);
        }

        // POST: Pasagers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PasagerId,Nume,IdentificareGalactica,AsistentaMedicala,MisiuneId")] Pasager pasager)
        {
            if (id != pasager.PasagerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pasager);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PasagerExists(pasager.PasagerId))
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
            ViewData["MisiuneId"] = new SelectList(_context.Misiuni, "MisiuneId", "Destinatie", pasager.MisiuneId);
            return View(pasager);
        }

        // GET: Pasagers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pasager = await _context.Pasageri
                .Include(p => p.Misiune)
                .FirstOrDefaultAsync(m => m.PasagerId == id);
            if (pasager == null)
            {
                return NotFound();
            }

            return View(pasager);
        }

        // POST: Pasagers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pasager = await _context.Pasageri.FindAsync(id);
            if (pasager != null)
            {
                _context.Pasageri.Remove(pasager);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PasagerExists(int id)
        {
            return _context.Pasageri.Any(e => e.PasagerId == id);
        }
    }
}
