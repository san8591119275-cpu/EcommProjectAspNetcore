using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.DataAccess.Repository.IRepository
{
    public interface IUnitofWork
    {
        ICovertypeRepository CoverType { get; }
        ICategoryRepostory Category { get; }
        ISP_call sP_Call { get; }
        IProductRepository Product { get; }
        
        ICompanyRepostiory Company { get; }
        IApplicationUserRepostiory Application { get; }

        IShoppingCartRepository ShoppingCart { get; }

        IOrderDetailRepository OrderDetail { get; }

        IOrderHeaderRepository OrderHeader { get; }




        void Save();

    }
}
