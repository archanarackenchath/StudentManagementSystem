using Microsoft.EntityFrameworkCore;
using StudentDbApi.Data;

var builder = WebApplication.CreateBuilder(args);



//// Register the DbContext using the connection string
//builder.Services.AddDbContext<EFStudentDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<EFStudentDbContext>(opt => opt.UseSqlServer(conn));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin()
                                        .AllowAnyMethod()
                                        .AllowAnyHeader());
});

// Add controllers
builder.Services.AddControllers();

// Swagger and other services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAll");
// Use Swagger and routing
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
