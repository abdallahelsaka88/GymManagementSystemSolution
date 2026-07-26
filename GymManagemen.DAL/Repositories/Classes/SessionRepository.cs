using GymManagemen.DAL.Models;
using GymManagemen.DAL.Repositories.Interfaces;
using GymManagementSystemSolution.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagemen.DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext context;

        public SessionRepository(GymDbContext context) : base(context)
        {
            this.context = context;
        }
        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync(CancellationToken ct)
        {
            return await context.Sessions.AsNoTracking()
                 .Include(S => S.Trainer)
                 .Include(S => S.Category).ToListAsync(ct);

        }

        public async Task<int> GetCountOfBookedSlotsAsync(int sessionId, CancellationToken ct = default)
        {
            return await context.Bookings.AsNoTracking().CountAsync(B => B.MemberId == sessionId);
        }
    }
}
