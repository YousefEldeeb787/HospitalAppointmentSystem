using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalAppointmentSystem.Data;
using HospitalAppointmentSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalAppointmentSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                DoctorsCount = await _context.Set<Doctor>().CountAsync(),
                PatientsCount = await _context.Set<Patient>().CountAsync(),
                ServicesCount = await _context.Set<Service>().CountAsync(),
                MessagesCount = await _context.Set<ContactMessage>().CountAsync(),

                RecentDoctors = await _context.Set<Doctor>().OrderByDescending(d => d.Id).Take(5).ToListAsync(),
                RecentPatients = await _context.Set<Patient>().OrderByDescending(p => p.Id).Take(5).ToListAsync(),
                RecentServices = await _context.Set<Service>().OrderByDescending(s => s.Id).Take(5).ToListAsync()
            };

            return View(model);  // This will use Views/Dashboard/Index.cshtml
        }
    }
}
