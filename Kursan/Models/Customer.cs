namespace Kursan.Models
{
        public class Customer
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public string Phone { get; set; }
            public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
        }
}
