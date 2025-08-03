using BackChatHT.Data;
using BackChatHT.Services;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<DatabaseContext>(options =>
    //options.UseSqlServer(connectionString));
options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BackChatDB;Trusted_Connection=True;"));


builder.Services.AddCors(options => {
    options.AddPolicy("PoliticaFront", policy => {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


builder.Services.AddScoped<MensagemService>();
builder.Services.AddScoped<BotRepositorio>();

var app = builder.Build();


app.UseCors("PoliticaFront");

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
