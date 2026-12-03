using Ecomm_project2_1034.DataAccess.Data;
using Ecomm_project2_1034.DataAccess.Repository.IRepository;
using Ecomm_project2_1034.Models;
using Ecomm_project2_1034.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository
{
   public  class Unitofwork:IUnitofWork
    {
        private readonly ApplicationDbContext _context; 
        public Unitofwork(ApplicationDbContext context)
        {
            _context = context;
            Category = new CategoryRepositorycs(context);
            CoverType = new CovertypeRepository(context);
            sP_Call = new SP_call(context);
            Product = new ProductRepository(context);
            Company = new CompanyRepostiory(context);
            Application = new ApplicationUserRepostiory(context);
            ShoppingCart = new ShoppingCartRepository(context);
            OrderHeader = new OrderHeaderRepository(context);
            OrderDetail = new OrderDetailRepository(context);

        }

        public ICovertypeRepository CoverType { private set; get; }
        public ICategoryRepostory Category { private set; get; }

        public ISP_call sP_Call { private set; get; }

        public IProductRepository Product { private set; get; }

        public ICompanyRepostiory Company { private set; get; }

        public IApplicationUserRepostiory Application { private set; get; }

        public IShoppingCartRepository ShoppingCart { private set; get; }

        public IOrderDetailRepository OrderDetail  { private set; get; }

    public IOrderHeaderRepository OrderHeader { private set; get; }
        public void Save()
        {
            _context.SaveChanges();
        }

    }
}
