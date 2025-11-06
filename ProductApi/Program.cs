using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Repositories;
using ProductApi.Repositories.Interfaces;
using ProductApi.Services;
using ProductApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ✅ Dependency Injection
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// ✅ Add Controllers
builder.Services.AddControllers();

// ✅ Swagger for .NET 8
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    // Endpoint của Swagger UI thường là "/swagger"
    app.UseSwaggerUI(); 
    // Nếu bạn muốn đường dẫn khác, bạn có thể truyền vào: app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tên API v1"));
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
