using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Models.ViewModels
{

        public class OutOfStockProductViewModel
        {
            public int OrderId { get; set; }         
            public string ProductName { get; set; }  
            public int ProductId { get; set; }      
            public bool IsDiscontinued { get; set; }  
        }
   

}
