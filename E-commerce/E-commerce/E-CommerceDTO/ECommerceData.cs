using System.ComponentModel.DataAnnotations;

namespace E_commerce.E_CommerceDTO
{
    public class ECommerceData
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Rating { get; set; }
        public string Location { get; set; }
        public int Phone_Number { get; set; }
    }
}
