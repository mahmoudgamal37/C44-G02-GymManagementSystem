using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Data.Repositories.Interfaces;
using GymManagementDAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace GymManagementDAL.Data.Repositories.Classes
{
    internal class MemberSessionRepository : IMemberSessionRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberSessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(MemberSession memberSession)
        {
            _dbContext.MemberSessions.Add(memberSession);
            return _dbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            var memberSession = _dbContext.MemberSessions.Find(id);
            if (memberSession is null) return 0;
            _dbContext.MemberSessions.Remove(memberSession);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<MemberSession> GetAll() => _dbContext.MemberSessions.ToList();

        public MemberSession? GetById(int id) => _dbContext.MemberSessions.Find(id);

        public int Update(MemberSession memberSession)
        {
            _dbContext.MemberSessions.Update(memberSession);
            return _dbContext.SaveChanges();
        }
    }
}
