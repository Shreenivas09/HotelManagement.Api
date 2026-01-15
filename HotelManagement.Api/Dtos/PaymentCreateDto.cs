namespace HotelManagement.Api.Dtos
{
    public class PaymentCreateDto
    {
        public int OrderId { get; set; }
        public string PaymentMode { get; set; } = null!;
    }
}
