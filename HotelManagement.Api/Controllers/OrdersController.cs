using HotelManagement.Api.Dtos;
using HotelManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public OrdersController(HotelDbContext context)
        {
            _context = context;
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderCreateDto dto)
        {
            var existingOrder = await _context.Orders
                .FirstOrDefaultAsync(o => o.TableId == dto.TableId && o.OrderStatus == "Open");

            if (existingOrder != null)
                return Ok(existingOrder.Id);

            var order = new Order
            {
                TableId = dto.TableId,
                OrderStatus = "Open",
                CreatedAt = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(order.Id);
        }

        // GET: api/Orders/table/1
        [HttpGet("table/{tableId}")]
        public async Task<ActionResult<OrderReadDto>> GetOrderByTable(int tableId)
        {
            var order = await _context.Orders
                .Where(o => o.TableId == tableId && o.OrderStatus == "Open")
                .Select(o => new OrderReadDto
                {
                    OrderId = o.Id,
                    TableId = o.TableId,
                    Status = o.OrderStatus,
                    GrandTotal = o.OrderItems.Sum(i => i.Price * i.Quantity),
                    Items = o.OrderItems.Select(i => new OrderItemReadDto
                    {
                        Id = i.Id,
                        ItemName = i.MenuItem.Name,
                        Price = i.Price,
                        Quantity = i.Quantity,
                        Total = i.Price * i.Quantity
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (order == null)
                return NotFound();

            return Ok(order);
        }
    }
}
