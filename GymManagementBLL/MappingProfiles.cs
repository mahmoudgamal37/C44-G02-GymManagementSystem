using AutoMapper;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Entities;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles() {
            
            #region Session Mapping
            CreateMap<Session, SessionViewModel>()
            .ForMember(SV => SV.TrainerName, Options => Options.MapFrom(S => S.SessionTrainer.Name))
            .ForMember(SV => SV.CategoryName, Options => Options.MapFrom(S => S.SessionCategory.CategoryName))
            .ForMember(SV => SV.AvailableSlots, Options => Options.Ignore());
            CreateMap<SessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap< UpdateSessionViewModel, Session>()
               .ForMember(S => S.Capacity, Options => Options.Ignore());
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>()
                .ForMember(dist => dist.Name, Options => Options.MapFrom(s => s.CategoryName));
            CreateMap<CreateSessionViewModel, Session>();
            #endregion

            #region Trainer Mapping
            CreateMap<Trainer, TrainerViewModel>()
                 .ForMember(TVM => TVM.Specialties, Options => Options.MapFrom(T => T.Specialties.ToString()))
                 .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                 $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"
             ));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(T => T.Address, op => op.MapFrom(CT => new Address()
                {
                    City = CT.City,
                    Street = CT.Street,
                    BuildingNumber = CT.BuildingNumber,
                }));





            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.EmailAddress, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.Specializations, opt => opt.MapFrom(src => src.Specialties))
                    .ReverseMap()
                    .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.EmailAddress))
                    .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
                    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                    {
                        City = src.City,
                        Street = src.Street,
                        BuildingNumber = src.BuildingNumber
                    }))
                    .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specializations));



            #endregion

            #region Plan Mapping

            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(P => P.Name))
                .ReverseMap()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PlanName));

            #endregion

            #region Member Mapping

            CreateMap<Member, MemberViewModel>()
                .ForMember(MVM => MVM.Gender, Options => Options.MapFrom(MVM => MVM.Gender.ToString()));

            CreateMap<Member, MemberToUpdateViewModel>()
                  .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                  .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                  .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                  .ReverseMap()
                  .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                  {
                      City = src.City,
                      Street = src.Street,
                      BuildingNumber = src.BuildingNumber
                  }));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    Street = src.Street,
                    City = src.City,
                    BuildingNumber = src.BuildingNumber
                }))
                .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => new HealthRecord
                {
                    Weight = src.HealthRecordViewModel.Weight,
                    Height = src.HealthRecordViewModel.Height,
                    BloodType = src.HealthRecordViewModel.BloodType,
                    Note = src.HealthRecordViewModel.Note
                }));


            CreateMap<HealthRecord, HealthRecordViewModel>(); 
            #endregion

        }
    }
}
