using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamProject.Models
{
    public class Cart
    {
        [Key]
        public int ID { get; set; }

        [Required]  
        public int UserID { get; set; }

        [Required]  
        public virtual User User { get; set; }

        public virtual ICollection<CartItem> Items { get; set; }
    }
}
