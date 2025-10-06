using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Data.Repositories.Interfaces;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.Repositories.Classes
{
    internal class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) {
            this._dbContext = dbContext;
        }
        public int Add(Trainer member)
        {
            _dbContext.Add(member);
            return _dbContext.SaveChanges();
        }

        public int Delete(int Id)
        {
            var Trainer = _dbContext.Trainers.Find(Id);
            if (Trainer is null) return 0;

            _dbContext.Remove(Trainer);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<Trainer> GetAll()
        {
         return _dbContext.Trainers.ToList();   
        }

        public Trainer? GetById(int id)
        {
            return _dbContext.Trainers.Find(id);
        }

        public int Update(Trainer member)
        {
            _dbContext.Update(member);
            return _dbContext.SaveChanges();
        }
    }
}
