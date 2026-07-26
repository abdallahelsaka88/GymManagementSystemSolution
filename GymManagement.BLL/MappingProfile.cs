using AutoMapper;
using GymManagemen.DAL.Models;
using GymManagement.BLL.ViewModels.Session;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapSession();



            //obj From Type Member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, O => O.MapFrom(S => new Address()
                {
                    BuildingNumber = S.BuildingNumber,
                    City = S.City,
                    Street = S.Street,
                }))
                .ForMember(D => D.HealthRecord, O => O.MapFrom(S => new HealthRecord()
                {
                    Height = S.HealthRecordViewModel.Height,
                    Weight = S.HealthRecordViewModel.Weight,
                    BloodType = S.HealthRecordViewModel.BloodType,
                    Note = S.HealthRecordViewModel.Note,
                }));


            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.DateOfBirth,
                O => O.MapFrom(S => S.DateOfBirth.ToShortDateString()))
                .ForMember(D => D.Address,
                O => O.MapFrom(S => $"{S.Address.BuildingNumber}- {S.Address.City} -{S.Address.Street}"));


            CreateMap<HealthRecord, HealthRecordViewModel>();


            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(D => D.City,
                O => O.MapFrom(S => S.Address.City))

                .ForMember(D => D.BuildingNumber,
                O => O.MapFrom(S => S.Address.BuildingNumber))

                .ForMember(D => D.Street,
                O => O.MapFrom(S => S.Address.Street));



        }


        private void MapSession()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelsectViewModel>();
            CreateMap<Category, CategorySelsectViewModel>();
        }

    }
}
