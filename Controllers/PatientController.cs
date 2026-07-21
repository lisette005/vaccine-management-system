using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;          // <-- needed for ILogger
using VaccineManagement.Models;
// using VaccineManagement.Data;            // uncomment if VaccineContext is in .Data namespace

public class PatientController : Controller
{
    private readonly VaccineContext _context;               // <-- single declaration
    private readonly ILogger<PatientController> _logger;

    public PatientController(VaccineContext context, ILogger<PatientController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: Patient/Create
    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new PatientViewModel
        {
            Vaccines = new SelectList(
                _context.Vaccines
                        .AsNoTracking()
                        .Where(v => v.TotalDosesLeft > 0),
                "Id", "Name")
        };
        return View(viewModel);
    }

    // POST: Patient/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PatientViewModel viewModel)
    {
        _logger.LogInformation("POST /Patient/Create: Name={Name}, VaccineId={VaccineId}, ModelStateValid={Valid}",
            viewModel?.Name, viewModel?.VaccineId, ModelState.IsValid);

        // Quick dump of ModelState errors (if any)
        if (!ModelState.IsValid)
        {
            foreach (var kvp in ModelState)
            {
                foreach (var err in kvp.Value.Errors)
                    _logger.LogWarning("ModelState error on key '{Key}': {Error}", kvp.Key, err.ErrorMessage);
            }

            viewModel.Vaccines = new SelectList(
                await _context.Vaccines.AsNoTracking()
                    .Where(v => v.TotalDosesLeft > 0)
                    .ToListAsync(),
                "Id", "Name");

            TempData["Error"] = "Please fix the validation errors below.";
            return View(viewModel);
        }

        // Ensure VaccineId exists
        if (!viewModel.VaccineId.HasValue)
        {
            ModelState.AddModelError("VaccineId", "Please choose a vaccine");

            viewModel.Vaccines = new SelectList(
                await _context.Vaccines.AsNoTracking()
                    .Where(v => v.TotalDosesLeft > 0)
                    .ToListAsync(),
                "Id", "Name");

            TempData["Error"] = "Please choose a vaccine.";
            return View(viewModel);
        }

        var vaccineId = viewModel.VaccineId.Value;

        // Validate vaccine stock
        var vaccine = await _context.Vaccines.FindAsync(vaccineId);
        _logger.LogInformation("Looked up vaccineId={Id}. Exists={Exists}, Stock={Stock}",
            vaccineId, vaccine != null, vaccine?.TotalDosesLeft);

        if (vaccine == null || vaccine.TotalDosesLeft <= 0)
        {
            ModelState.AddModelError("", "Selected vaccine is out of stock.");

            viewModel.Vaccines = new SelectList(
                await _context.Vaccines.AsNoTracking()
                    .Where(v => v.TotalDosesLeft > 0)
                    .ToListAsync(),
                "Id", "Name");

            TempData["Error"] = "Selected vaccine is out of stock.";
            return View(viewModel);
        }

        // Save
        var patient = new Patient
        {
            Name = viewModel.Name,
            VaccineId = vaccineId,
            FirstDose = DateTime.UtcNow
        };

        vaccine.TotalDosesLeft -= 1;
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Added patient '{patient.Name}'.";
        return RedirectToAction(nameof(Index));
    }


    // GET: Patient
    public async Task<IActionResult> Index()
    {
        var patients = await _context.Patients
                                     .Include(p => p.Vaccine)
                                     .AsNoTracking()
                                     .ToListAsync();
        return View(patients);
    }

    // POST: ReceivedSecondDose
    [HttpPost]
    public async Task<IActionResult> ReceivedSecondDose(int id)
    {
        var patient = await _context.Patients
                                    .Include(p => p.Vaccine)
                                    .FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null) return NotFound();

        if (patient.SecondDose.HasValue || patient.Vaccine.TotalDosesLeft <= 0)
            return RedirectToAction(nameof(Index));

        patient.SecondDose = DateTime.UtcNow;
        patient.Vaccine.TotalDosesLeft -= 1;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    // POST: Patient/Delete
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    var patient = await _context.Patients.FindAsync(id);
    if (patient == null)
    {
        TempData["Error"] = "Patient not found.";
        return RedirectToAction(nameof(Index));
    }

    // OPTIONAL: if you want to return a dose to stock when deleting the record:
    // var vaccine = await _context.Vaccines.FindAsync(patient.VaccineId);
    // if (vaccine != null) vaccine.TotalDosesLeft += patient.SecondDose.HasValue ? 2 : 1;

    _context.Patients.Remove(patient);
    await _context.SaveChangesAsync();

    TempData["Success"] = $"Deleted patient '{patient.Name}'.";
    return RedirectToAction(nameof(Index));
}

}
