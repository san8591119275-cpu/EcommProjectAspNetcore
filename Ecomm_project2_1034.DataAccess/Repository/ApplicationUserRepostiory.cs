using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository
{
    public class ApplicationUserRepostiory:Repository<ApplicationUser>,IApplicationUserRepostiory
    {
        private readonly ApplicationDbContext _context;
        public ApplicationUserRepostiory(ApplicationDbContext context):base(context) 
        {
            _context = context;
        }
    }
}
