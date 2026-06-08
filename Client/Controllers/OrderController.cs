using InventoryService.Protos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentService;


namespace Client.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly InventoryGrpc.InventoryGrpcClient _inventoryClient;
        private readonly PaymentGrpc.PaymentGrpcClient _paymentClient;

        public OrderController(
            InventoryGrpc.InventoryGrpcClient inventoryClient,
            PaymentGrpc.PaymentGrpcClient paymentClient)
        {
            _inventoryClient = inventoryClient;
            _paymentClient = paymentClient;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
        {
            var inventoryResult = await _inventoryClient.DeductQuantityAsync(
                new DeductQuantityRequest
                {
                    ItemName = request.ItemName,
                    Quantity = request.Quantity
                });

            if (!inventoryResult.Success)
            {
                return BadRequest(inventoryResult.Message);
            }

            var paymentResult = await _paymentClient.DeductBalanceAsync(
                new DeductBalanceRequest
                {
                    UserName = request.UserName,
                    Amount = request.Amount
                });

            if (!paymentResult.Success)
            {
                return BadRequest(paymentResult.Message);
            }

            return Ok("Order created successfully");
        }
    }
}

public class CreateOrderRequest
{
    public string UserName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public double Amount { get; set; }
}