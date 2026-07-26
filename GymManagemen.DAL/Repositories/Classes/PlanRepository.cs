using GymManagemen.DAL.Repositories.Interfaces;
using GymManagementSystemSolution.DbContexts;
using GymManagementSystemSolution.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagemen.DAL.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan> ,IPlanRepository
    {
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext context) :base(context) //Ask CL R To Inject OBJ From GymDBContext
        {
            _context = context;
        }

       

        
    }
}
