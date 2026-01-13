using Arkitektur.WebUI.DTOs.AppointmentDtos;
using Arkitektur.WebUI.Services.AppointmentServices;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AppointmentController(IAppointmentService _appointmentService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await _appointmentService.GetAllAsync();
            return View(response.Data);
        }
        public IActionResult Createappointment()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Createappointment(CreateAppointmentDto appointmentDto)
        {
            await _appointmentService.CreateAsync(appointmentDto);

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Editappointment(int id)
        {
            var response = await _appointmentService.GetByIdAsync(id);

            return View(response.Data);
        }
        [HttpPost]
        public async Task<IActionResult> Editappointment(UpdateAppointmentDto appointmentDto)
        {
            await _appointmentService.UpdateAsync(appointmentDto);

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Deleteappointment(int id)
        {
            await _appointmentService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
