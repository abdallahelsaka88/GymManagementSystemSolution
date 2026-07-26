using GymManagemen.DAL.Models;
using GymManagemen.DAL.Repositories.Interfaces;
using GymManagement.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagement.PL.Controllers
{
    public class MembersController : Controller
    {
        //private readonly IGenericRepository<Member> _memberRepository;

        private readonly IMemberServices _memberService;

        public MembersController(IMemberServices memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);

            ////TO Send Extra Data To View Using ViewData
            //ViewData["Data01"] = "Hello From View Data";

            ////TO Send Extra Data To View Using ViewBag
            //ViewBag.Data02 = "Hello From View Bag";

            ////Temp Data
            //TempData["Data03"] = "Hello From Temp Data";


            return View(members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid) //Server-side validation 
            {
                var result = await _memberService.CreateMemberAsync(model, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Member created successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed To Create Member";

                }



                return RedirectToAction("Index");

            }



            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> MemberDetails(int id, CancellationToken ct)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found!!";
                return RedirectToAction("Index");
            }

            return View(result);
        }


        [HttpGet]
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            var result = await _memberService.GetMemberHealthRecordAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Health Record Not Found!!";
                return RedirectToAction("Index");
            }
            return View(result);
        }




        [HttpGet]
        public async Task<IActionResult> EditMember(int id, CancellationToken ct)
        {
            var result = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(result);
        }



        [HttpPost]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {

            if (ModelState.IsValid) //Server-side validation 
            {
                var result = await _memberService.UpdateMemberAsync(id, model, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Member Udated successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed To Update Member";

                }
                return RedirectToAction("Index");

            }
            return View(model);
        }




        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _memberService.GetMemberDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Delete Member";

            }
            return RedirectToAction("Index");

        }

    }
}
