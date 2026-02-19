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
    public class NavasController : Controller
    {
        private readonly PortSpatialContext _context;

        public NavasController(PortSpatialContext context)
        {
            _context = context;
        }

        // GET: Navas
        public async Task<IActionResult> Index()
        {
            var portSpatialContext = _context.Nave.Include(n => n.Doc);
            return View(await portSpatialContext.ToListAsync());
        }

        // GET: Navas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nava = await _context.Nave
                .Include(n => n.Doc)
                .FirstOrDefaultAsync(m => m.NavaId == id);
            if (nava == null)
            {
                return NotFound();
            }

            return View(nava);
        }

        // GET: Navas/Create
        public IActionResult Create()
        {
            ViewData["DocId"] = new SelectList(_context.Docuri, "DocId", "NumeSector");
            return View();
        }

        // POST: Navas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NavaId,Nume,TipNava,DocId")] Nava nava)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nava);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DocId"] = new SelectList(_context.Docuri, "DocId", "NumeSector", nava.DocId);
            return View(nava);
        }

        // GET: Navas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nava = await _context.Nave.FindAsync(id);
            if (nava == null)
            {
                return NotFound();
            }
            ViewData["DocId"] = new SelectList(_context.Docuri, "DocId", "NumeSector", nava.DocId);
            return View(nava);
        }

        // POST: Navas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NavaId,Nume,TipNava,DocId")] Nava nava)
        {
            if (id != nava.NavaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nava);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NavaExists(nava.NavaId))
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
            ViewData["DocId"] = new SelectList(_context.Docuri, "DocId", "NumeSector", nava.DocId);
            return View(nava);
        }

        // GET: Navas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nava = await _context.Nave
                .Include(n => n.Doc)
                .FirstOrDefaultAsync(m => m.NavaId == id);
            if (nava == null)
            {
                return NotFound();
            }

            return View(nava);
        }

        // POST: Navas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nava = await _context.Nave.FindAsync(id);
            if (nava != null)
            {
                _context.Nave.Remove(nava);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NavaExists(int id)
        {
            return _context.Nave.Any(e => e.NavaId == id);
        }
    }
}
