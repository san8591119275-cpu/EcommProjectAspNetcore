using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository
{
    public class Repository<T>:IRepository<T> where T : class

    {
        private readonly ApplicationDbContext _context;
        internal DbSet<T> dbset;
        public Repository(ApplicationDbContext context)
        {
            _context= context;  
            dbset= _context.Set<T>();

        }
            
            public void Add(T entity)
        {
            dbset.Add(entity);
        }

        public void update(T entity)
        {
            _context.ChangeTracker.Clear();
          dbset.Update(entity);
        }

        public void Remove(T entity)
        {
            dbset.Remove(entity);
        }

        public void Remove(int id)
        {
            dbset.Remove(get(id));
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            dbset.RemoveRange(entities);
        }

        public T get(int id)
        {
            return dbset.Find(id);
        }

        public IEnumerable<T> GetAll(
    Expression<Func<T, bool>> filter = null,
    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
    string includeproperties = null)
        {
            // Check if dbset is not null
            if (dbset == null)
            {
                throw new InvalidOperationException("DbSet is null");
            }

            IQueryable<T> query = dbset;

            // Apply filter if provided
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // Handle include properties, ensuring it is split and used correctly
            if (!string.IsNullOrEmpty(includeproperties))
            {
                foreach (var includeprop in includeproperties.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeprop);
                }
            }

            // Apply ordering if provided
            if (orderBy != null)
            {
                return orderBy(query).ToList(); // Safely call ToList on ordered query
            }

            // Return the query as a list
            return query.ToList(); // Safely call ToList on the final query
        }


        public T firstordefault(Expression<Func<T, bool>> Filter = null,
            
           string includeproperties = null,string v = null)
        {
            IQueryable<T> query = dbset;
            if (Filter != null)
                query = query.Where(Filter);
            if (includeproperties != null)
            {
                foreach (var includeprop in includeproperties.Split(new[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries)) 
                {
                    query = query.Include(includeprop);

                }
            }
            return query.FirstOrDefault();
        }
        public int GetProductSalesCount(int productId)
        {
            return _context.OrderDetails
                      .Where(od => od.ProductId == productId)
                      .Sum(od => (int?)od.Count) ?? 0;
        }


    }
}
