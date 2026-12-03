using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository
{
    public class OrderHeaderRepository:Repository<OrderHeader>,IOrderHeaderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderHeaderRepository(ApplicationDbContext context):base(context) 
        {
            _context = context; 
        }

        public IEnumerable<OrderHeader> GetAll()
        {
            return _context.OrderHeaders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Select(o => new OrderHeader
                {
                    Id = o.Id,
                    Name=o.Name,
                    OrderTotal= o.OrderTotal,
                    OrderDate = o.OrderDate,
                    PaymentDate = o.PaymentDate ?? DateTime.MinValue.ToString(), 
                                                                      
                })
                .ToList();
        }


        public string FirstOrDefault(Func<object, bool> value, string includeProperties)
        {
            throw new NotImplementedException();
        }
    }
}


