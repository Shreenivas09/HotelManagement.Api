namespace HotelManagement.Api.Dtos
{
    public class OrderItemReadDto
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }
}
