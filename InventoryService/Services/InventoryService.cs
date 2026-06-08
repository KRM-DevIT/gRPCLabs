using Grpc.Core;
using InventoryService.Protos;
using static InventoryService.Protos.InventoryGrpc;

namespace InventoryService.Services
{
    public class InventoryService : InventoryGrpcBase
    {
            private static Dictionary<string, int> _stock = new()
            
                {
                    { "Mobile", 10 },
                    { "T-Shirt", 5 },
                    { "Mac-Pro",50 }
                };

        public override Task<DeductQuantityResponse> DeductQuantity(DeductQuantityRequest request, ServerCallContext context)
        {
            if (!_stock.ContainsKey(request.ItemName) || _stock[request.ItemName] < request.Quantity)
            {
                return Task.FromResult(new DeductQuantityResponse
                {
                    Success = false,
                    Message = "Quantity not enough"
                });
            }

            _stock[request.ItemName] -= request.Quantity;

            return Task.FromResult(new DeductQuantityResponse
            {
                Success = true,
                Message = "Quantity deducted"
            });
        }
    }
}
