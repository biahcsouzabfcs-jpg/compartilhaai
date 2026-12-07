using System.Text;
using AutoMapper;
using Compartilhaai.Api.Data.Contexts;
using Compartilhaai.Api.Data.Repository;
using Compartilhaai.Api.Exceptions;
using Compartilhaai.Api.Models;
using Compartilhaai.Api.Services;
using Compartilhaai.Api.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

#region INICIALIZANDO O BANCO DE DADOS
var connectionString = builder.Configuration.GetConnectionString("DatabaseConnection");
builder.Services.AddDbContext<DatabaseContext>(opt =>
    opt.UseOracle(connectionString).EnableSensitiveDataLogging(true)
);
#endregion

#region Registro de Servicos e Repositorios
builder.Services.AddScoped<IEquipamentoRepository, EquipamentoRepository>();
builder.Services.AddScoped<IPontoColetaRepository, PontoColetaRepository>();
builder.Services.AddScoped<IDescarteRepository, DescarteRepository>();
builder.Services.AddScoped<IInspecaoRepository, InspecaoRepository>();
builder.Services.AddScoped<INotificacaoRepository, NotificacaoRepository>();

builder.Services.AddScoped<IEquipamentoService, EquipamentoService>();
builder.Services.AddScoped<IPontoColetaService, PontoColetaService>();
builder.Services.AddScoped<IDescarteService, DescarteService>();
builder.Services.AddScoped<IInspecaoService, InspecaoService>();
builder.Services.AddScoped<INotificacaoService, NotificacaoService>();
builder.Services.AddScoped<IAuthService, AuthService>();
#endregion

#region AutoMapper
var mapperConfig = new MapperConfiguration(c =>
{
    c.AllowNullCollections = true;
    c.AllowNullDestinationValues = true;

    c.CreateMap<EquipamentoModel, EquipamentoViewModel>();
    c.CreateMap<EquipamentoCreateViewModel, EquipamentoModel>();

    c.CreateMap<PontoColetaModel, PontoColetaViewModel>();
    c.CreateMap<PontoColetaCreateViewModel, PontoColetaModel>();

    c.CreateMap<DescarteModel, DescarteViewModel>()
        .ForMember(dest => dest.NomeEquipamento, opt => opt.MapFrom(src => src.Equipamento != null ? src.Equipamento.Nome : null))
        .ForMember(dest => dest.NomePontoColeta, opt => opt.MapFrom(src => src.PontoColeta != null ? src.PontoColeta.Nome : null));
    c.CreateMap<DescarteCreateViewModel, DescarteModel>();

    c.CreateMap<InspecaoModel, InspecaoViewModel>()
        .ForMember(dest => dest.NomeEquipamento, opt => opt.MapFrom(src => src.Equipamento != null ? src.Equipamento.Nome : null));
    c.CreateMap<InspecaoCreateViewModel, InspecaoModel>();

    c.CreateMap<NotificacaoModel, NotificacaoViewModel>();
    c.CreateMap<NotificacaoCreateViewModel, NotificacaoModel>();
});

IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);
#endregion

#region Autenticação JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "f+ujXAKHk00L5jlMXo2XhAWawsOoihNP10iAM251LS057+X7uBMQgwPju6yzyePi";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
#endregion

#region Tratamento Global de Exceções e Swagger
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Compartilhaaí Reversa API - ESG",
        Version = "v1",
        Description = "API RESTful para gestão de logística reversa de equipamentos eletrônicos (ESG) em ASP.NET Core 8."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira apenas o token JWT gerado no endpoint /api/Auth/login"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});
#endregion

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exposto como partial para permitir o uso de WebApplicationFactory<Program> nos testes xUnit
public partial class Program { }