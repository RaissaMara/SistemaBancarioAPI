using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SistemaBancarioAPI.DATA;
using SistemaBancarioAPI.Authentication;
using SistemaBancarioAPI.Repositories;
using SistemaBancarioAPI.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Para o Entify:
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");

builder.Services.AddDbContext<BancoContext>(options =>
options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<JwtService>();

//Registro de Injeções de dependência:
builder.Services.AddScoped<IContaRepository, ContaRepository>();

// Registro dos Serviços
builder.Services.AddScoped<IContaService, ContaService>();

//Configuração do JWT
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true, //Verifica se o token foi de fato assinado corretamento
            IssuerSigningKey = new SymmetricSecurityKey(key), // usa a chave secreta para validar o token
            ValidateIssuer = true, // valida quem criou o token
            ValidIssuer = builder.Configuration["Jwt:Issuer"], // quem criou o token
            ValidateAudience = true, // valida para quem o token foi criado
            ValidAudience = builder.Configuration["Jwt:Audience"], // para quem o token foi criado
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapControllers();

app.Run();
