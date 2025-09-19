using Microsoft.EntityFrameworkCore;
using Realstate.Application.Services;
using Realstate.Domain.Repositories;
using Realstate.Infrastructure.Persistence;
using Realstate.Infrastructure.Repositories;
using Realstate.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("RealstateDb"));

builder.Services.AddScoped<IApartmentRepository, ApartmentRepository>();
builder.Services.AddScoped<IApartmentService, ApartmentService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.Apartments.Any())
    {
        context.Apartments.Add(new Apartment 
        { 
            Id = Guid.NewGuid(), 
            Title = "Sample Apartment 1", 
            Description = "A nice place", 
            Address = "123 Main St", 
            Price = 250000, 
            IsForSale = true, 
            IsForRent = false 
        });
        context.Apartments.Add(new Apartment 
        { 
            Id = Guid.NewGuid(), 
            Title = "Sample Apartment 2", 
            Description = "Cozy rental", 
            Address = "456 Elm St", 
            Price = 1200, 
            IsForSale = false, 
            IsForRent = true 
        });
        await context.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
