using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await sessionService.GetAllSessionAsync(ct);
            return View(result);
        }


        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetAllTrainersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Categories = new SelectList(await sessionService.GetAllCategoriesForDropDownAsync(ct), "Id", "CategoryName");
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await sessionService.CreateSessionAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session created successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed To Create Session";

                }

                return RedirectToAction("Index");
            }
            return View(model);
        }



    }
}
