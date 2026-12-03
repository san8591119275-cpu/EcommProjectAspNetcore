using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class

    {
        void Add(T entity);
        void update(T entity);
        void Remove(T entity);
        void Remove(int id);
        void RemoveRange(IEnumerable<T> entities);
        T get(int id);
        IEnumerable<T> GetAll(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy =null,
            string includeproperties = null
            );
        T firstordefault(
            Expression<Func<T, bool>> filter = null,
            string includeproperties = null
,
            string v = null
            );
        // Add new method to get product sales count by ProductId
        int GetProductSalesCount(int productId);
    }
}
