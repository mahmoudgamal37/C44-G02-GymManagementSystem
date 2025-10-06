using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.Repositories.Interfaces
{
    internal interface ITrainerRepository
    {
        //Get All
        IEnumerable<Trainer> GetAll();
        //Get By Id
        Trainer? GetById(int id);
        //Add
        int Add(Trainer member);
        //Update
        int Update(Trainer member);
        //Delete
        int Delete(int Id);
    }
}
