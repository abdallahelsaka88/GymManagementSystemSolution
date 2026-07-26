using GymManagemen.DAL.Repositories.Interfaces;
using GymManagementSystemSolution.DbContexts;
using GymManagementSystemSolution.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        //Open Connection With Database
        //private readonly GymDbContext _context = new GymDbContext();

        private readonly IGenericRepository<Plan> _planRepository;




        //Ask CLR To Inject An OBJ From Class Which Implement IPlanRepository
        public PlanController(IGenericRepository<Plan> planRepository) 
        {
            _planRepository = planRepository;
        }


        //Index action method to display the list of plans

        //GET: /Plan/Index ---=>List All Plans
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            //var plans = await _context.Plans.ToListAsync();
            // Logic to retrieve and display the list of plans

           var plans= await _planRepository.GetAllAsync(ct :ct);

            return View (plans);
        }




        //Details action : method to display the details of a specific plan

        public async Task<IActionResult> Details(int id ,CancellationToken ct)
        {
            //var plan = await _context.Plans.FirstOrDefaultAsync(P => P.Id == id);
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null) return RedirectToAction(nameof(Index));

            //Else
            return View(plan);

        }

    }
}
