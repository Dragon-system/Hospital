using Hospital.DataAccess;
using Hospital.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Controllers
{
    public class DoctorController : Controller
    {
      private readonly  ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index()
        {

            return View();
        }
        public IActionResult BookAppointment()
        {
            var doctors = _context.Doctors.AsQueryable()
            .Skip(0).Take(6);
            return View(doctors);
        }
        public IActionResult CompleteAppointment(int id)
		{
			var appointment = _context.Appointments
		.Include(a => a.doctor)
		.Include(a => a.Users)
        .FirstOrDefault(e=> e.UserId == id);
		

			if (appointment == null)
				return NotFound();

			return View(appointment);
		}
		[HttpPost]
		public IActionResult CompleteAppointment(Appointment model)
		{
			_context.Appointments.Update(model);
			_context.SaveChanges();

			return RedirectToAction("Index");
		}

		public IActionResult ReservationsManagement()
        {
            return View();
        }

    }
}
