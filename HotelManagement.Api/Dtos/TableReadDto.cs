namespace HotelManagement.Api.Dtos
{
    public class TableReadDto
    {
        public int Id { get; set; }
        public string TableNumber { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
