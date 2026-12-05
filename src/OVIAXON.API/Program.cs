
namespace OVIAXON.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            
            builder.Services.AddMemoryCache(options =>
            {
                // حد أقصى صارم لحجم الذاكرة المؤقتة (مثلاً 100 ميجابايت)
                // يتم احتساب Size=1 لكل إدخال، لذا 100MB تعني ~100 مليون إدخال (عملياً ملايين)
                options.SizeLimit = 100 * 1024 * 1024; // 100 MB
                options.CompactionPercentage = 0.25; // عند الوصول للحد، أزل 25% من الإدخالات
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
