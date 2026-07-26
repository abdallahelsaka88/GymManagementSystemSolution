using AutoMapper;
using GymManagemen.DAL;
using GymManagemen.DAL.Models;
using GymManagemen.DAL.Repositories.Interfaces;
using GymManagement.BLL.Services.Interfaces;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public MemberServices
            (
                IUnitOfWork unitOfWork,
                IMapper mapper
            )
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            //Logic to create a new member 
            //Check Email
            var emailExists = await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Email == model.Email, ct);

            //Check Phone
            var phoneExists = await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Phone == model.Phone, ct);

            if (emailExists || phoneExists) return false;
            //Auto Mapper
            var member = mapper.Map<Member>(model);


            //---------------------------------------------------------------------------------
            //Casting [Mapping] From CreateMemberViewModel To Member
            //var member = new Member()
            //{
            //    Name = model.Name,
            //    Email = model.Email,
            //    Phone = model.Phone,
            //    Gender = model.Gender,
            //    Address = new Address()
            //    {
            //        BuildingNumber = model.BuildingNumber,
            //        City = model.City,
            //        Street = model.Street
            //    },
            //    HealthRecord = new HealthRecord()
            //    {
            //        Height = model.HealthRecordViewModel.Height,
            //        Weight = model.HealthRecordViewModel.Weight,
            //        BloodType = model.HealthRecordViewModel.BloodType,
            //        Note = model.HealthRecordViewModel.Note
            //    },
            //};
            //Add To Databse
            unitOfWork.GetRepository<Member>().Add(member);
            var count = await unitOfWork.SaveChangesAsync(ct);
            return count > 0;
        }








        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct)
        {
            var members = await unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);


            var memberViewModels = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberViewModels;
        }






        public async Task<bool> DeleteMemberAsync(int memberId, CancellationToken ct)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);

            if (member == null) return false;

            var hasfutureSession = await unitOfWork.GetRepository<Booking>().AnyAsync(B => B.MemberId == memberId && B.Session.StartDate > DateTime.Now);
            if (hasfutureSession) return false;
            unitOfWork.GetRepository<Member>().Delete(member);
            var count = await unitOfWork.SaveChangesAsync(ct);
            return count > 0;
        }





        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);

            if (member == null) return null;

            var model = mapper.Map<MemberViewModel>(member);
            var activeMemberShip = await unitOfWork.GetRepository<MemberShip>().FirstOrDefaultAsync(M => M.MemberId == memberId && M.EndDate > DateTime.Now);
            if (activeMemberShip is not null)
            {
                model.Phone = activeMemberShip.Plan.Name;
                model.MembershipStartDate = activeMemberShip.CreatedAt.ToString();
                model.MembershipEndDate = activeMemberShip.EndDate.ToString();
            }

            return model;
        }



        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct)
        {
            var healthRecord = await unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(H => H.MemberId == memberId, ct);
            if (healthRecord is null) return null;



            var model = mapper.Map<HealthRecordViewModel>(healthRecord);
            return model;
        }





        public async Task<bool> UpdateMemberAsync(int memberId, MemberToUpdateViewModel model, CancellationToken ct)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null) return false;
            //Check Email
            var emailExists = await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Email == model.Email && m.Id != m.Id, ct);

            //Check Phone
            var phoneExists = await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Phone == model.Phone && m.Id != m.Id, ct);

            if (emailExists || phoneExists) return false;



            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.City = model.City;
            member.Address.Street = model.Street;
            unitOfWork.GetRepository<Member>().Update(member);
            var count = await unitOfWork.SaveChangesAsync(ct);
            return count > 0;
        }
        
        
        
        
        public async Task<MemberToUpdateViewModel> GetMemberToUpdateAsync(int memberId, CancellationToken ct)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null) return null;

            var model = mapper.Map<MemberToUpdateViewModel>(member);
            return model;
        }
    }
}
