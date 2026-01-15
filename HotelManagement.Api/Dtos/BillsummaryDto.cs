namespace HotelManagement.Api.Dtos
{
    public class BillsummaryDto
    {
        
            public int OrderId { get; set; }
            public decimal SubTotal { get; set; }
            public decimal Tax { get; set; }
            public decimal GrandTotal { get; set; }
        }

    }

