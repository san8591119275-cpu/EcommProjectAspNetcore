using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project2_1034.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]

        public string Description { get; set; }
        [Required]

        public string Author { get; set; }
        [Required]

        public string ISBN { get; set; }
        [Range(1,1000)]
        public int ListPrice { get; set; }
        [Range(1,1000)]
        public int Price { get; set; }
        [Range(1,1000)]
        public int Price50 { get; set; }
        [Range(1,1000)]
        public int Price100 { get; set;}
       
        [Display (Name ="Image Url")]
        public string ImageUrl { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        [Required]
        [Display(Name = "CoverType")]
        public int CovertypeID { get; set; }
        public  Covertype CoverType { get; set; }
        public bool IsDiscontinued { get; set; } // Add this property
    }
}
