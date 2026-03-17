using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamProject.Models
{
    public class CartItem
    {
        [Key]
        public int ID { get; set; }

        [Required]  
        public int CartID { get; set; }

        [Required]  
        public virtual Cart Cart { get; set; }

        [Required]  
        public int ProductID { get; set; }

        [Required]  
        public virtual Product Product { get; set; }

        public int Quantity { get; set; }
    }
}
