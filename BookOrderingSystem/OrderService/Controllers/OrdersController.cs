using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.DTOs.RequestDto;
using OrderService.Interfaces;
using System.Security.Claims;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        //here i created the private method to get the userId
        private int? GetUserId()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (int.TryParse(userIdValue, out var userId))
                return userId;

            return null;
        }

        [HttpPost("createOrder")]
        public async Task<IActionResult> CreateOrder( CreateOrderDto dto, CancellationToken cancellationToken)
        {
            

            var userId = GetUserId();
            //var userIdValue = User.FindFirstValue(
            //    ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _orderService.CreateOrderAsync(
                userId.Value, dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = result.OrderId },
                result);
        }

        [HttpGet("GetOrderByid/{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            //var userIdValue = User.FindFirstValue(
            //    ClaimTypes.NameIdentifier);

            //if (!int.TryParse(userIdValue, out var userId))
            //    return Unauthorized();
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();
            var result = await _orderService.GetOrderByIdAsync(
                id, userId.Value);

            if (result == null)
                return NotFound("Order not found.");

            return Ok(result);
        }

        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            //var userIdValue = User.FindFirstValue(
            //    ClaimTypes.NameIdentifier);

            //if (!int.TryParse(userIdValue, out var userId))
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized();

            var result = await _orderService.GetMyOrdersAsync(userId.Value);

            return Ok(result);
        }
    }
}