using Ecomm_project2_1034.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository.IRepository
{
    public interface IOrderHeaderRepository : IRepository<OrderHeader>
    {
        IEnumerable<OrderHeader> GetAll();
        string FirstOrDefault(Func<object, bool> value, string includeProperties);
    }
}
