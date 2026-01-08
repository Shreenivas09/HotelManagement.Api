namespace HotelManagement.Api.Dtos
{
    public class OrderReadDto
    {
        public int OrderId { get; set; }
        public int TableId { get; set; }
        public string Status { get; set; } = null!;
        public decimal GrandTotal { get; set; }
        public List<OrderItemReadDto> Items { get; set; } = new();
    }
}
