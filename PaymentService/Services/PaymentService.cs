
using Grpc.Core;

namespace PaymentService.Services
{
    public class PaymentService : PaymentGrpc.PaymentGrpcBase
    {
        private static Dictionary<string, double> _balances = new()
            {
                { "Ahmed", 1000 },
                { "Ali", 50 }
            };

        public override Task<DeductBalanceResponse> DeductBalance(DeductBalanceRequest request, ServerCallContext context)
        {
            if (!_balances.ContainsKey(request.UserName) || _balances[request.UserName] < request.Amount)
            {
                return Task.FromResult(new DeductBalanceResponse
                {
                    Success = false,
                    Message = "Insufficient balance Or User Not Found"
                });
            }

            _balances[request.UserName] -= request.Amount;

            return Task.FromResult(new DeductBalanceResponse
            {
                Success = true,
                Message = "Balance deducted"
            });
        }
    }
}
