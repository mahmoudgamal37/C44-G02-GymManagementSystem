using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Data.Repositories.Interfaces;
using GymManagementDAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace GymManagementDAL.Data.Repositories.Classes
{
    internal class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(Membership membership)
        {
            _dbContext.Memberships.Add(membership);
            return _dbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            var membership = _dbContext.Memberships.Find(id);
            if (membership is null) return 0;
            _dbContext.Memberships.Remove(membership);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<Membership> GetAll() => _dbContext.Memberships.ToList();

        public Membership? GetById(int id) => _dbContext.Memberships.Find(id);

        public int Update(Membership membership)
        {
            _dbContext.Memberships.Update(membership);
            return _dbContext.SaveChanges();
        }
    }
}
