using System.Text;
using System.Text.Json.Serialization;
using AutoCare.Application;
using AutoCare.Domain;
using AutoCare.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var b = WebApplication.CreateBuilder(args);
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(b.Configuration["Jwt:Key"]!));
b.Services.AddSingleton(key);
b.Services.AddDbContext<Db>(o => o.UseSqlServer(b.Configuration.GetConnectionString("Default")));
b.Services.AddAutoMapper(typeof(MappingProfile));
b.Services.AddScoped<IAuthService, AuthService>();
b.Services.AddScoped<ICrudService<CustomerDto>, CrudService<Customer, CustomerDto>>();
b.Services.AddScoped<ICrudService<VehicleDto>, CrudService<Vehicle, VehicleDto>>();
b.Services.AddScoped<ICrudService<MechanicDto>, CrudService<Mechanic, MechanicDto>>();
b.Services.AddScoped<ICrudService<AppointmentDto>, AppointmentService>();
b.Services.AddScoped<ICrudService<RepairDto>, CrudService<Repair, RepairDto>>();
b.Services.AddScoped<ICrudService<InvoiceDto>, CrudService<Invoice, InvoiceDto>>();
b.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = c => new BadRequestObjectResult(new { message = c.ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage }));
b.Services.AddAuthentication("Bearer").AddJwtBearer(o => o.TokenValidationParameters = new() { IssuerSigningKey = key, ValidateIssuer = false, ValidateAudience = false });
b.Services.AddEndpointsApiExplorer();
b.Services.AddSwaggerGen();
var app = b.Build();

using (var s = app.Services.CreateScope())
{
    var db = s.ServiceProvider.GetRequiredService<Db>().Database;
    if (!db.GetMigrations().Any()) throw new InvalidOperationException("No migrations found. Run: dotnet ef migrations add Initial (see README).");
    db.Migrate();
}
app.Use(async (c, next) =>
{
    try { await next(); }
    catch (Exception e) when (!c.Response.HasStarted)
    {
        app.Logger.LogError(e, "Request failed");
        var (code, message) = e switch
        {
            BusinessException => (400, e.Message),
            DbUpdateException => (409, "This record is linked to other records, or a linked record is missing."),
            _ => (500, "Server error. Check the API log.")
        };
        c.Response.StatusCode = code;
        await c.Response.WriteAsJsonAsync(new { message });
    }
});
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
