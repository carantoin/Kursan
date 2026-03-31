using System.ComponentModel.DataAnnotations;

namespace Kursan.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
