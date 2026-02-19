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
    public class MisiunesController : Controller
    {
        private readonly PortSpatialContext _context;

        public MisiunesController(PortSpatialContext context)
        {
            _context = context;
        }

        // GET: Misiunes
        public async Task<IActionResult> Index()
        {
            var portSpatialContext = _context.Misiuni.Include(m => m.Nava).Include(m => m.Pilot);
            return View(await portSpatialContext.ToListAsync());
        }

        // GET: Misiunes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var misiune = await _context.Misiuni
                .Include(m => m.Nava)
                .Include(m => m.Pilot)
                .FirstOrDefaultAsync(m => m.MisiuneId == id);
            if (misiune == null)
            {
                return NotFound();
            }

            return View(misiune);
        }

        // GET: Misiunes/Create
        public IActionResult Create()
        {
            ViewData["NavaId"] = new SelectList(_context.Nave, "NavaId", "Nume");
            // MODIFICARE: Folosim NumeComplet pentru afisare in loc de Grad sau ID
            ViewData["PilotId"] = new SelectList(_context.Piloti, "PilotId", "NumeComplet");
            return View();
        }

        // POST: Misiunes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MisiuneId,Destinatie,DataLansare,NavaId,PilotId")] Misiune misiune)
        {
            if (ModelState.IsValid)
            {
                _context.Add(misiune);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["NavaId"] = new SelectList(_context.Nave, "NavaId", "Nume", misiune.NavaId);
            ViewData["PilotId"] = new SelectList(_context.Piloti, "PilotId", "NumeComplet", misiune.PilotId);
            return View(misiune);
        }

        // GET: Misiunes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var misiune = await _context.Misiuni.FindAsync(id);
            if (misiune == null)
            {
                return NotFound();
            }
            ViewData["NavaId"] = new SelectList(_context.Nave, "NavaId", "Nume", misiune.NavaId);
            // MODIFICARE: Folosim NumeComplet pentru afisare
            ViewData["PilotId"] = new SelectList(_context.Piloti, "PilotId", "NumeComplet", misiune.PilotId);
            return View(misiune);
        }

        // POST: Misiunes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MisiuneId,Destinatie,DataLansare,NavaId,PilotId")] Misiune misiune)
        {
            if (id != misiune.MisiuneId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(misiune);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MisiuneExists(misiune.MisiuneId))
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
            ViewData["NavaId"] = new SelectList(_context.Nave, "NavaId", "Nume", misiune.NavaId);
            ViewData["PilotId"] = new SelectList(_context.Piloti, "PilotId", "NumeComplet", misiune.PilotId);
            return View(misiune);
        }

        // GET: Misiunes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var misiune = await _context.Misiuni
                .Include(m => m.Nava)
                .Include(m => m.Pilot)
                .FirstOrDefaultAsync(m => m.MisiuneId == id);
            if (misiune == null)
            {
                return NotFound();
            }

            return View(misiune);
        }

        // POST: Misiunes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var misiune = await _context.Misiuni.FindAsync(id);
            if (misiune != null)
            {
                _context.Misiuni.Remove(misiune);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MisiuneExists(int id)
        {
            return _context.Misiuni.Any(e => e.MisiuneId == id);
        }
    }
}