using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeamProject.Models
{
    public class Category
    {
        [Key]
        public int ID { get; set; }
        public string Name_ { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
