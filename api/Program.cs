using api;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader()
            .AllowAnyOrigin()
            .AllowAnyMethod();
    });
});
builder.Services.AddOpenApi();
builder.Services.AddFastEndpoints();
builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseInMemoryDatabase("TodoApiDB"));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("AllowAll");
app.MapFastEndpoints();
app.Run();
