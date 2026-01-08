using HotelManagement.Api.Dtos;
using HotelManagement.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly HotelDbContext _context;

        public OrderItemsController(HotelDbContext context)
        {
            _context = context;
        }

        // POST: api/OrderItems
        [HttpPost]
        public async Task<IActionResult> AddOrderItem(OrderItemCreateDto dto)
        {
            var existingItem = await _context.OrderItems
                .FirstOrDefaultAsync(i =>
                    i.OrderId == dto.OrderId &&
                    i.MenuItemId == dto.MenuItemId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                var menuItem = await _context.MenuItems.FindAsync(dto.MenuItemId);

                if (menuItem == null)
                    return BadRequest("Invalid MenuItem");

                var orderItem = new OrderItem
                {
                    OrderId = dto.OrderId,
                    MenuItemId = dto.MenuItemId,
                    Quantity = dto.Quantity,
                    Price = menuItem.Price
                };

                _context.OrderItems.Add(orderItem);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        // DELETE: api/OrderItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null)
                return NotFound();

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
