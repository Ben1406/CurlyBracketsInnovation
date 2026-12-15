using Microsoft.EntityFrameworkCore;
using webApi;
using WebApi.Data;
using WebApi.Reports;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(Globals.dbConnectionString()));

builder.Services.AddSingleton<SedlerFactory>();

var app = builder.Build();

Log.Write("WebApi starter");

app.UsePathBase(new PathString("/api"));

app.UseHttpsRedirection();
app.UseRouting();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseCors(options => options
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod());
}
else
{
    app.UseCors(options => options
    .WithOrigins(
        "https://lcvinderup.dk",
        "https://www.lcvinderup.dk",
        "https://admin.lcvinderup.dk"
        )
    .AllowAnyHeader()
    .AllowAnyMethod());
}

app.UseAuthorization();
app.MapControllers();

var response = await PublicApiClient.SyncAllAddressFor7830();

Log.Write("WebApi startet");

app.Run();
