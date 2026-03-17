using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamProject.Models
{
    public class Order
    {
        [Key]
        public int ID { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }

        [Required]  
        public int UserID { get; set; }

        [Required]  
        public virtual User User { get; set; }

        [Required]  
        public int StatusID { get; set; }

        [Required] 
        public virtual OrderStatus Status { get; set; }

        public virtual ICollection<OrderItem> Items { get; set; }
    }
}
