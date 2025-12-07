using FableNest.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FableNest.DataAccess.Repository.IRepository
{
    public interface ICategory :IRepository<Category>
    {
        void Update(Category cat);

        void Save();
    }
}
