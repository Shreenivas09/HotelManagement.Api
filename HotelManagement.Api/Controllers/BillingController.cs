using HotelManagement.Api.Dtos;
using HotelManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public BillingController(HotelDbContext context)
        {
            _context = context;
        }

        // =========================================
        // GET: api/Billing/order/{orderId}
        // Preview bill before payment
        // =========================================
        [HttpGet("order/{orderId}")]
        public async Task<ActionResult<BillsummaryDto>> GetBill(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return NotFound("Order not found");

            if (order.OrderStatus == "Closed")
                return BadRequest("Order already closed");

            var subTotal = order.OrderItems.Sum(i => i.Price * i.Quantity);
            var tax = subTotal * 0.05m; // 5% tax
            var grandTotal = subTotal + tax;

            var bill = new BillsummaryDto
            {
                OrderId = orderId,
                SubTotal = subTotal,
                Tax = tax,
                GrandTotal = grandTotal
            };

            return Ok(bill);
        }

        // =========================================
        // POST: api/Billing/pay
        // Pay and close order
        // =========================================
        [HttpPost("pay")]
        public async Task<IActionResult> PayBill(PaymentCreateDto dto)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId);

            if (order == null)
                return NotFound("Order not found");

            if (order.OrderStatus == "Closed")
                return BadRequest("Order already closed");

            if (!order.OrderItems.Any())
                return BadRequest("Cannot pay for empty order");

            var totalAmount = order.OrderItems
                .Sum(i => i.Price * i.Quantity);

            var payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = totalAmount,
                PaymentMode = dto.PaymentMode,
                PaidAt = DateTime.Now
            };

            _context.Payments.Add(payment);

            order.OrderStatus = "Closed";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Payment successful",
                OrderId = order.Id,
                AmountPaid = totalAmount,
                PaymentMode = dto.PaymentMode
            });
        }
    }
}
