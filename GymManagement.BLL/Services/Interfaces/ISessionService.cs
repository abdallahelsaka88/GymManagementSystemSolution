using GymManagemen.DAL.Models;
using GymManagement.BLL.ViewModels.Session;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        //Get All Sessions
        Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct);
        Task<IEnumerable<TrainerSelsectViewModel>> GetAllTrainersForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<CategorySelsectViewModel>> GetAllCategoriesForDropDownAsync(CancellationToken ct = default);
    }
}
