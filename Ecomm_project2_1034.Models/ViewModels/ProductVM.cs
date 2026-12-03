using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Models.ViewModels
{
    public class ProductVM
    {
        public Product Product { get; set; }
        public IEnumerable<SelectListItem>CategoryList  { get; set; }
        public IEnumerable<SelectListItem> CovertypeList  { get; set; }

        public int SalesCount { get; set; }

        public bool IsDiscontinued { get; set; } 
    }
}
