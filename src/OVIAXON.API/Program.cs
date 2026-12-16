
namespace OVIAXON.API
{
    /// <summary>
    /// MAIN APPLICATION CLASS
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Start
        /// </summary>
        /// <param name="args"></param>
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
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("FrontendPolicy", policy =>
                {
                    policy
                        .WithOrigins("https://app.oviaxon.com", "https://localhost:3000") // ضع هنا دومين/بورت موقعك فقط
                        .WithMethods("GET", "POST", "PUT", "DELETE")
                        .WithHeaders("Content-Type", "Authorization");
                    // ملاحظة: إذا كنت تستخدم Cookies أو Credentials مع WithOrigins، أضف:
                    // .AllowCredentials();
                });
            });

            builder.Services.AddSignalR(options =>
            {
                options.EnableDetailedErrors = true;
                options.MaximumReceiveMessageSize = 1024 * 1024; // 1 MB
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
