using GymManagemen.DAL.Models;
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
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _context;
        public MemberRepository(GymDbContext context) :base(context) //Ask CLR To Inject OBJ From GymDBContext
        {
            _context = context;
        }

        
    }
}
