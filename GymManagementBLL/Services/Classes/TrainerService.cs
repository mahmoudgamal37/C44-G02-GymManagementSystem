using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Data.Repositories.Interfaces;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    internal class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var allTrainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (allTrainers is null ||  !allTrainers.Any()) return []; // Why allTrainers can be null

            return allTrainers.Select(trainer => new TrainerViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialization = trainer.Specialties.ToString(),

            });

        }

        public bool CreateTrainer(CreateTrainerViewModel model)
        {
            if (HasExistEmail(model.Email) || HasExistPhone(model.Phone))
                return false;

            try
            {
                Trainer trainer = new Trainer()
                {
                    Phone = model.Phone,
                    Name = model.Name,
                    Email = model.Email,
                    Address = new Address()
                    {
                        City = model.City,
                        BuildingNumber = model.BuildingNumber,
                        Street = model.Street,
                    },
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    Specialties = model.Specializations,

                };

                _unitOfWork.GetRepository<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {

                return false;
            }
        }


        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null) return null;

            return new TrainerViewModel()
            {
                Name = trainer.Name,
                Phone = trainer.Phone,
                Email = trainer.Email,
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
                Specialization = trainer.Specialties.ToString(),
                
            };
        }

        public UpdateTrainerViewModel? GetTrainerToUpdate(int trainerId)
        {
            
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null) return null;

            return new UpdateTrainerViewModel() 
            {
                Name= trainer.Name,
                EmailAddress = trainer.Email,
                PhoneNumber = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNumber,
                City = trainer.Address.City,
                Street = trainer.Address.Street,
                Specializations = trainer.Specialties,
            };

        }

        public bool UpdateTrainerDetails(UpdateTrainerViewModel model, int trainerId)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();
            var trainerUpdated = trainerRepo.GetById(trainerId);
            if (trainerUpdated is null) return false;

            if (HasExistEmail(model.EmailAddress) || HasExistPhone(model.PhoneNumber))
                return false;

            try
            {
                trainerUpdated.Email = model.EmailAddress;
                trainerUpdated.Phone = model.PhoneNumber;
                trainerUpdated.Address.BuildingNumber = model.BuildingNumber;
                trainerUpdated.Address.City = model.City;
                trainerUpdated.Address.Street = model.Street;
                trainerUpdated.Specialties = model.Specializations;

                trainerRepo.Update(trainerUpdated);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch (Exception)
            {

                return false;
            }
        }
        public bool DeleteTrainer(int trainerId)
        {
            var trainerRepo = _unitOfWork.GetRepository<Trainer>();


            var trainer = trainerRepo.GetById(trainerId);
            if (trainer == null) return false;

            var futureSessions = _unitOfWork.GetRepository<Session>().GetAll(s => s.TrainerId == trainerId && s.EndDate > DateTime.Now).Any();
            if (futureSessions) return false;
            try
            {

                trainerRepo.Delete(trainer);
                return _unitOfWork.SaveChanges() > 0;


            }
            catch (Exception)
            {

                return false;
            }
        }

        #region Helper

        private bool HasExistEmail(string email) {
            return _unitOfWork.GetRepository<Trainer>().GetAll(T=>T.Email == email).Any();
        
        }
        private bool HasExistPhone(string phone) {
            return _unitOfWork.GetRepository<Trainer>().GetAll(T=>T.Email == phone).Any();
        
        }

        #endregion
    }
}
