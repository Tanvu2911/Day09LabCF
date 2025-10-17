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
    public class VvtSan_PhamController : Controller
    {
        private readonly VvtDay09LabCFContext _context;

        public VvtSan_PhamController(VvtDay09LabCFContext context)
        {
            _context = context;
        }

        // GET: VvtSan_Pham
        public async Task<IActionResult> Index()
        {
            return View(await _context.vvtSan_Phams.ToListAsync());
        }

        // GET: VvtSan_Pham/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vvtSan_Pham = await _context.vvtSan_Phams
                .FirstOrDefaultAsync(m => m.vvtId == id);
            if (vvtSan_Pham == null)
            {
                return NotFound();
            }

            return View(vvtSan_Pham);
        }

        // GET: VvtSan_Pham/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: VvtSan_Pham/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("vvtId,vvtMaSanPham,vvtTenSanPham,vvtHinhAnh,vvtSoLuong,vvtDonGia,vvtLoaiSanPham")] VvtSan_Pham vvtSan_Pham)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vvtSan_Pham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vvtSan_Pham);
        }

        // GET: VvtSan_Pham/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vvtSan_Pham = await _context.vvtSan_Phams.FindAsync(id);
            if (vvtSan_Pham == null)
            {
                return NotFound();
            }
            return View(vvtSan_Pham);
        }

        // POST: VvtSan_Pham/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("vvtId,vvtMaSanPham,vvtTenSanPham,vvtHinhAnh,vvtSoLuong,vvtDonGia,vvtLoaiSanPham")] VvtSan_Pham vvtSan_Pham)
        {
            if (id != vvtSan_Pham.vvtId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vvtSan_Pham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VvtSan_PhamExists(vvtSan_Pham.vvtId))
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
            return View(vvtSan_Pham);
        }

        // GET: VvtSan_Pham/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vvtSan_Pham = await _context.vvtSan_Phams
                .FirstOrDefaultAsync(m => m.vvtId == id);
            if (vvtSan_Pham == null)
            {
                return NotFound();
            }

            return View(vvtSan_Pham);
        }

        // POST: VvtSan_Pham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var vvtSan_Pham = await _context.vvtSan_Phams.FindAsync(id);
            if (vvtSan_Pham != null)
            {
                _context.vvtSan_Phams.Remove(vvtSan_Pham);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VvtSan_PhamExists(long id)
        {
            return _context.vvtSan_Phams.Any(e => e.vvtId == id);
        }
    }
}
