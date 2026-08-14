using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using q5.Models;

namespace q5.Controllers
{
    public class MobileInfoesController : Controller
    {
        private readonly Q5Context _context;

        public MobileInfoesController(Q5Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var mobileInfos = _context.MobileInfos
                .Include(m => m.Manufacturer);

            return View(await mobileInfos.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileInfo = await _context.MobileInfos
                .Include(m => m.Manufacturer)
                .FirstOrDefaultAsync(m => m.MobileId == id);

            if (mobileInfo == null)
            {
                return NotFound();
            }

            return View(mobileInfo);
        }

        public IActionResult Create()
        {
            ViewData["ManufacturerId"] = new SelectList(
                _context.Manufacturers,
                "ManufacturerId",
                "ManufacturerName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("MobileId,MobileName,Price,Ram,Storage,ManufacturerId")]
            MobileInfo mobileInfo)
        {
            ModelState.Remove("Manufacturer");

            if (ModelState.IsValid)
            {
                _context.MobileInfos.Add(mobileInfo);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ManufacturerId"] = new SelectList(
                _context.Manufacturers,
                "ManufacturerId",
                "ManufacturerName",
                mobileInfo.ManufacturerId);

            return View(mobileInfo);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileInfo = await _context.MobileInfos
                .FirstOrDefaultAsync(m => m.MobileId == id);

            if (mobileInfo == null)
            {
                return NotFound();
            }

            ViewData["ManufacturerId"] = new SelectList(
                _context.Manufacturers,
                "ManufacturerId",
                "ManufacturerName",
                mobileInfo.ManufacturerId);

            return View(mobileInfo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("MobileId,MobileName,Price,Ram,Storage,ManufacturerId")]
            MobileInfo mobileInfo)
        {
            ModelState.Remove("Manufacturer");

            if (id != mobileInfo.MobileId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var oldMobileInfo = await _context.MobileInfos
                    .FirstOrDefaultAsync(m => m.MobileId == id);

                if (oldMobileInfo == null)
                {
                    return NotFound();
                }

                oldMobileInfo.MobileName = mobileInfo.MobileName;
                oldMobileInfo.Price = mobileInfo.Price;
                oldMobileInfo.Ram = mobileInfo.Ram;
                oldMobileInfo.Storage = mobileInfo.Storage;
                oldMobileInfo.ManufacturerId = mobileInfo.ManufacturerId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["ManufacturerId"] = new SelectList(
                _context.Manufacturers,
                "ManufacturerId",
                "ManufacturerName",
                mobileInfo.ManufacturerId);

            return View(mobileInfo);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileInfo = await _context.MobileInfos
                .Include(m => m.Manufacturer)
                .FirstOrDefaultAsync(m => m.MobileId == id);

            if (mobileInfo == null)
            {
                return NotFound();
            }

            return View(mobileInfo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mobileInfo = await _context.MobileInfos
                .FindAsync(id);

            if (mobileInfo != null)
            {
                _context.MobileInfos.Remove(mobileInfo);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}