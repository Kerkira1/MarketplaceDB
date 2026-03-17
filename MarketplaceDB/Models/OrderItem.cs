using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamProject.Models
{
    public class OrderItem
    {
        [Key]
        public int ID { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        [Required]  
        public int OrderID { get; set; }

        [Required]  
        public virtual Order Order { get; set; }

        [Required]  
        public int ProductID { get; set; }

        [Required]  
        public virtual Product Product { get; set; }
    }
}
