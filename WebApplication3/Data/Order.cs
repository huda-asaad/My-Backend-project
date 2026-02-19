using System.Text.Json.Serialization;

namespace WebApplication3.Data
{
    public class Order
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }

        public int CustomerId { get; set; }

        [JsonIgnore]
        public Product? Product { get; set; }

        [JsonIgnore]
        public AppUser? Customer { get; set; }
    }
}