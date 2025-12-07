using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using FableNest.DataAccess.Data;
using FableNest.DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FableNest.DataAccess.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {

        private readonly ApplicationDBContext _db;
        internal DbSet<T> dbSet;
        public Repository( ApplicationDBContext db  )
        {
            _db = db;
            this.dbSet=_db.Set<T>();    //this mean that dbset==category or product
        }
        public void Add(T entity)
        {
            dbSet.Add(entity);    
            throw new NotImplementedException();
        }

        public void Delete( T entity)
        {
                dbSet.Remove(entity);
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public void DeleteAll(IEnumerable<T> entity)
        {
            dbSet.RemoveRange(entity);
            throw new NotImplementedException();
        }

        public T Get(Expression<Func<T,bool>> filter)

        {
            IQueryable<T> query = dbSet;
            query = query.Where(filter);
            return query.FirstOrDefault();
            throw new NotImplementedException();
        }

        public IEnumerable<T> GetAll()
        {
            IQueryable<T> query = dbSet;
            return query.ToList();
            throw new NotImplementedException();
        }
    }
}
