using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HospitalAppointmentSystem.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Services
        public async Task<IActionResult> Index()
        {
            var services = _context.Service
                .Include(s => s.Doctor)
                .Include(s => s.Patient);
            return View(await services.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.DoctorId = new SelectList(_context.Doctors, "Id", "Name");
            ViewBag.PatientId = new SelectList(_context.Patients, "Id", "Name");
            ViewBag.ServiceNames = new List<string>
    {
        "General Checkup",
        "X-Ray",
        "Blood Test",
        "MRI Scan",
        "Ultrasound",
        "Dental Cleaning"
    };

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,DoctorId,PatientId")] Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Add(service);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ServiceNames = new List<string> { "General Checkup",
        "X-Ray",
        "Blood Test",
        "MRI Scan",
        "Ultrasound",
        "Dental Cleaning" };
            ViewBag.DoctorId = new SelectList(_context.Doctors, "Id", "Name");
            ViewBag.PatientId = new SelectList(_context.Patients, "Id", "Name");
            return View(service);
        }



        // GET: Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var service = await _context.Service
                .Include(s => s.Doctor)
                .Include(s => s.Patient)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null) return NotFound();

            // Load doctors & patients
            ViewBag.DoctorId = new SelectList(_context.Doctors, "Id", "Name", service.DoctorId);
            ViewBag.PatientId = new SelectList(_context.Patients, "Id", "Name", service.PatientId);

            // Service name options
            ViewBag.ServiceNames = new List<string>
    {
        "General Checkup",
        "X-Ray",
        "Blood Test",
        "MRI Scan",
        "Ultrasound",
        "Dental Cleaning"
    };

            return View(service);
        }


        // POST: Services/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,DoctorId,PatientId")] Service service)
        {
            if (id != service.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(service);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceExists(service.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // If validation fails, repopulate dropdowns
            ViewBag.DoctorId = new SelectList(_context.Doctors, "Id", "Name", service.DoctorId);
            ViewBag.PatientId = new SelectList(_context.Patients, "Id", "Name", service.PatientId);

            return View(service);
        }



        // GET: Services/Delete/5
        // GET: Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var service = await _context.Service
                .Include(s => s.Doctor)      // Include doctor details
                .Include(s => s.Patient)     // Include patient details
                .FirstOrDefaultAsync(m => m.Id == id);

            if (service == null) return NotFound();

            return View(service);
        }


        // POST: Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _context.Service.FindAsync(id);
            if (service != null)
            {
                _context.Service.Remove(service);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ServiceExists(int id)
        {
            return _context.Service.Any(e => e.Id == id);
        }
    }
}
