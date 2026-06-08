
using InventoryService.Protos;
using PaymentService;

namespace Client
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



            builder.Services.AddGrpcClient<InventoryGrpc.InventoryGrpcClient>(o =>
            {
                o.Address = new Uri("https://localhost:7153");
            });

            builder.Services.AddGrpcClient<PaymentGrpc.PaymentGrpcClient>(o =>
            {
                o.Address = new Uri("https://localhost:7032");
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
