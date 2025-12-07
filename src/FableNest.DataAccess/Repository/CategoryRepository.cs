using FableNest.DataAccess.Data;
using FableNest.DataAccess.Repository.IRepository;
using FableNest.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FableNest.DataAccess.Repository
{
    public class CategoryRepository : Repository<Category>, ICategory
    {
        private readonly ApplicationDBContext _db;
        public CategoryRepository(ApplicationDBContext db): base (db)
        {
                
        }
       
        public void Save()
        {
            _db.SaveChanges();
            throw new NotImplementedException();
        }

        public void Update(Category cat)
        {
            _db.Category.Update(cat);
            _db.Update(cat);
            throw new NotImplementedException();
        }
    }
}
