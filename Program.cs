using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s34434.Infrastructure;
using PJATK_APBD_Cw8_s34434.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IHospitalService, HospitalService>();

builder.Services.AddDbContext<HospitalContext>(opt =>
{
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("Default"));
        

});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt => opt.SwaggerEndpoint("/openapi/v1.json", "My API V1"));

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();