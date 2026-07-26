using AutoMapper;
using GymManagemen.DAL;
using GymManagemen.DAL.Models;
using GymManagemen.DAL.Models.Enums;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionServices : ISessionService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SessionServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            //Checks
            if (model.EndDate <= model.StartDate) return false;
            if (model.StartDate <= DateTime.Now) return false;
            if (model.Capacity < 1 || model.Capacity > 25) return false;


            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, ct);
            if (trainer is null) return false;

            var category = await unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId, ct);
            if (category is null) return false;

            var isValid = Enum.TryParse<TrainerSpecialicty>(category.CategoryName, out var categorySpeciality);
            if (!isValid || trainer.Speciality != categorySpeciality) return false;

            var session = mapper.Map<Session>(model);

            unitOfWork.GetRepository<Session>().Add(session);
            var count = await unitOfWork.SaveChangesAsync(ct);
            return count > 0;
        }


        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct)
        {
            var sessions = await unitOfWork.sessionRepository
                .GetAllSessionsWithTrainerAndCategoryAsync(ct);
            if (sessions is null || !sessions.Any()) return null;
            //Mapping
            var mappedSessions = sessions.Select(S => new SessionViewModel()
            {
                Id = S.Id,
                Capacity = S.Capacity,
                CategoryName = S.Category.CategoryName,
                TrainerName = S.Trainer.Name,
                Description = S.Description,
                StartDate = S.StartDate,
                EndDate = S.EndDate,
            });
            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - await unitOfWork.sessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            }

            return mappedSessions;
        }

        public async Task<IEnumerable<TrainerSelsectViewModel>> GetAllTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await unitOfWork.GetRepository<Trainer>().GetAllAsync(false, ct);
            return mapper.Map<IEnumerable<TrainerSelsectViewModel>>(trainers);
        }



        public async Task<IEnumerable<CategorySelsectViewModel>> GetAllCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var categories = await unitOfWork.GetRepository<Category>().GetAllAsync(false, ct);
            return mapper.Map<IEnumerable<CategorySelsectViewModel>>(categories);
        }
    }
}
