using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VaccineManagement.Models;

namespace VaccineManagement.Controllers
{
    public class VaccineController : Controller
    {
        private readonly VaccineContext _context;

        public VaccineController(VaccineContext context)
        {
            _context = context;
        }

        // GET: Vaccine
        public async Task<IActionResult> Index() => View(await _context.Vaccines.ToListAsync());

        // GET: Vaccine/New
        public IActionResult New()
        {
            return View();
        }

        // POST: Vaccine/New
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> New([Bind("Name,DosesRequired,DaysBetweenDoses")] Vaccine vaccine)
        {
            if (ModelState.IsValid)
            {
                vaccine.TotalDosesReceived = 0; 
                _context.Add(vaccine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vaccine);
        }

        // GET: Vaccine/NewDoses
        public IActionResult NewDoses()
        {
            ViewBag.VaccineList = new SelectList(_context.Vaccines, "Id", "Name");
            return View();
        }

        // POST: Vaccine/NewDoses
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewDoses([Bind("VaccineId,NewDosesReceived")] NewDosesViewModel model)
        {
            if (ModelState.IsValid)
            {
                var vaccine = await _context.Vaccines.FindAsync(model.VaccineId);
                if (vaccine == null)
                {
                    return NotFound();
                }

                vaccine.TotalDosesReceived += model.NewDosesReceived;
                _context.Update(vaccine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.VaccineList = new SelectList(_context.Vaccines, "Id", "Name");
            return View(model);
        }

        // GET: Vaccine/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vaccine = await _context.Vaccines.FindAsync(id);
            if (vaccine == null)
            {
                return NotFound();
            }
            return View(vaccine);
        }

        // POST: Vaccine/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,DosesRequired,DaysBetweenDoses,TotalDosesReceived")] Vaccine vaccine)
        {
            if (id != vaccine.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vaccine);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VaccineExists(vaccine.Id))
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
            return View(vaccine);
        }

        private bool VaccineExists(int id)
        {
            return _context.Vaccines.Any(e => e.Id == id);
        }
    }
}



