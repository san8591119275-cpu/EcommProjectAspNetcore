using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository
{
    public class CategoryRepositorycs:Repository<Category>,ICategoryRepostory
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepositorycs(ApplicationDbContext context)

            : base(context) 
        {
            _context = context;
        }
    }
}
