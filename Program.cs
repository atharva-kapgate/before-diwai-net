using Serilog;
using Microsoft.EntityFrameworkCore;
using relationship.Contex;



Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Serilog/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();






var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// Add services to the container.


//  Register controllers with JSON options to handle circular references




builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
    });
//  Swagger setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();





// Register both DbContexts
builder.Services.AddDbContext<RelationshipContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));





builder.Services.AddDbContext<LoadingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseLazyLoadingProxies());








var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
