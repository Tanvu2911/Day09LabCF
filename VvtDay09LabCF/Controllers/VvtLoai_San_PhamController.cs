using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VvtDay09LabCF.Models;

namespace VvtDay09LabCF.Controllers
{
    public class VvtLoai_San_PhamController : Controller
    {
        private readonly VvtDay09LabCFContext _context;

        public VvtLoai_San_PhamController(VvtDay09LabCFContext context)
        {
            _context = context;
        }

        // GET: VvtLoai_San_Pham
        public async Task<IActionResult> Index()
        {
            return View(await _context.vvtLoai_San_Phams.ToListAsync());
        }

        // GET: VvtLoai_San_Pham/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vvtLoai_San_Pham = await _context.vvtLoai_San_Phams
                .FirstOrDefaultAsync(m => m.vvtId == id);
            if (vvtLoai_San_Pham == null)
            {
                return NotFound();
            }

            return View(vvtLoai_San_Pham);
        }

        // GET: VvtLoai_San_Pham/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: VvtLoai_San_Pham/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("vvtId,vvtMaLoai,vvtTenLoai,vvtTrangThai")] VvtLoai_San_Pham vvtLoai_San_Pham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vvtLoai_San_Pham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vvtLoai_San_Pham);
        }

        // GET: VvtLoai_San_Pham/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vvtLoai_San_Pham = await _context.vvtLoai_San_Phams.FindAsync(id);
            if (vvtLoai_San_Pham == null)
            {
                return NotFound();
            }
            return View(vvtLoai_San_Pham);
        }

        // POST: VvtLoai_San_Pham/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("vvtId,vvtMaLoai,vvtTenLoai,vvtTrangThai")] VvtLoai_San_Pham vvtLoai_San_Pham)
        {
            if (id != vvtLoai_San_Pham.vvtId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vvtLoai_San_Pham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VvtLoai_San_PhamExists(vvtLoai_San_Pham.vvtId))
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
            return View(vvtLoai_San_Pham);
        }

        // GET: VvtLoai_San_Pham/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vvtLoai_San_Pham = await _context.vvtLoai_San_Phams
                .FirstOrDefaultAsync(m => m.vvtId == id);
            if (vvtLoai_San_Pham == null)
            {
                return NotFound();
            }

            return View(vvtLoai_San_Pham);
        }

        // POST: VvtLoai_San_Pham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var vvtLoai_San_Pham = await _context.vvtLoai_San_Phams.FindAsync(id);
            if (vvtLoai_San_Pham != null)
            {
                _context.vvtLoai_San_Phams.Remove(vvtLoai_San_Pham);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VvtLoai_San_PhamExists(long id)
        {
            return _context.vvtLoai_San_Phams.Any(e => e.vvtId == id);
        }
    }
}
