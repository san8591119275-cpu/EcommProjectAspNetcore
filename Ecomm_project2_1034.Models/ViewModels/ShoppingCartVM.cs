using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Models.ViewModels
{
    public class ShoppingCartVM
    {
        public IEnumerable<ShoppingCart>ListCart { get; set; }

        public OrderHeader OrderHeader { get; set; }

        public List<OrderHeader> UserAddresses { get; set; }

        // Add this property to store the selected product IDs
    
        public bool IsSelected { get; set; }

      

        public List<int> SelectedItems { get; set; } = new List<int>();
        public IEnumerable<OrderHeader> PreviousAddresses { get; set; }


    }
}
