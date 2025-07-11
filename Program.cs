using BidsRegistrationAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Define a CORS policy name
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
      policy =>
      {
          policy.WithOrigins(
              "http://localhost:3000",
              "https://cadastrolicitacao.barbosa.zip",
              "https://cadastro-licitacoes-barbosa885s-projects.vercel.app/",
              "https://cadastro-licitacoes.vercel.app"
              )
                .AllowAnyHeader()
                .AllowAnyMethod();
      });
});

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionStringMySql = builder.Configuration.GetConnectionString("ConnectionMySql");
builder.Services.AddDbContext<BidsRegistrationAPIDbContext>(options =>
    {
        options.UseMySql(
            connectionStringMySql,
            ServerVersion.AutoDetect(connectionStringMySql)
        );
    }
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(MyAllowSpecificOrigins);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
