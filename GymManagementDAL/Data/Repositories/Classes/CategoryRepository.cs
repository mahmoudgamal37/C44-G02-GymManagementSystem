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
    internal class CategoryRepository : ICategoryRepository
    {
        private readonly GymDbContext _dbContext;

        public CategoryRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public int Add(Category category)
        {
         _dbContext.Add(category);
            return _dbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            var Category = _dbContext.Categories.Find(id);
            if (Category is null) return 0;
             _dbContext.Remove(Category);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<Category> GetAll()
        {
            return _dbContext.Categories.ToList();
        }

        public Category? GetById(int id)
        {
            return _dbContext.Categories.Find(id);
        }

        public int Update(Category category)
        {
            _dbContext.Update(category);
            return _dbContext.SaveChanges();
        }
    }
}
