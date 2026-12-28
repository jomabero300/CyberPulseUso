using CyberPulseUso.Backend.Configuration;
using CyberPulseUso.Backend.Data;
using CyberPulseUso.Backend.Helpers;
using CyberPulseUso.Backend.Repositories.Implementations;
using CyberPulseUso.Backend.Repositories.Implementations.Gene;
using CyberPulseUso.Backend.Repositories.Implementations.Lnpa;
using CyberPulseUso.Backend.Repositories.Interfaces;
using CyberPulseUso.Backend.Repositories.Interfaces.Gene;
using CyberPulseUso.Backend.Repositories.Interfaces.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Implementations;
using CyberPulseUso.Backend.UnitsOfWork.Implementations.Gene;
using CyberPulseUso.Backend.UnitsOfWork.Implementations.Lnpa;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Gene;
using CyberPulseUso.Backend.UnitsOfWork.Interfaces.Lnpa;
using CyberPulseUso.Shared.Entities.Gene;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
const string CorsPolicy = "AllowSpecificOrigen";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles)
    .AddDataAnnotationsLocalization()
    .AddViewLocalization();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];


builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApplicationDbContext>(x =>
    x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<SeedDb>();



builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(IGenericUnitOfWork<>), typeof(GenericUnitOfWork<>));

builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<ICityUnitOfWork, CityUnitOfWork>();

builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<ICountryUnitOfWork, CountryUnitOfWork>();

builder.Services.AddScoped<INeighborhoodRepository, NeighborhoodRepository>();
builder.Services.AddScoped<INeighborhoodUnitOfWork, NeighborhoodUnitOfWork>();

builder.Services.AddScoped<IStateRepository, StateRepository>();
builder.Services.AddScoped<IStateUnitOfWork, StateUnitOfWork>();

builder.Services.AddScoped<IStatuRepository, StatuRepository>();
builder.Services.AddScoped<IStatuUnitOfWork, StatuUnitOfWork>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IUserUnitOfWork, UserUnitOfWork>();


builder.Services.AddScoped<IIvaRepository, IvaRepository>();
builder.Services.AddScoped<IIvaUnitOfWork, IvaUnitOfWork>();

builder.Services.AddScoped<ILogAuditoriaRepository, LogAuditoriaRepository>();
builder.Services.AddScoped<ILogAuditoriaUnitOfWork, LogAuditoriaUnitOfWork>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryUnitOfWork, CategoryUnitOfWork>();

builder.Services.AddScoped<IChargeRepository, ChargeRepository>();
builder.Services.AddScoped<IChargeUnitOfWork, ChargeUnitOfWork>();

builder.Services.AddScoped<IChargeTypeRepository, ChargeTypeRepository>();
builder.Services.AddScoped<IChargeTypeUnitOfWork, ChargeTypeUnitOfWork>();

builder.Services.AddScoped<IConventionRepository, ConventionRepository>();
builder.Services.AddScoped<IConventionUnitOfWork, ConventionUnitOfWork>();

builder.Services.AddScoped<IConventionValueRepository, ConventionValueRepository>();
builder.Services.AddScoped<IConventionValueUnitOfWork, ConventionValueUnitOfWork>();

builder.Services.AddScoped<IDirectGroupRepository, DirectGroupRepository>();
builder.Services.AddScoped<IDirectGroupUnitOfWork, DirectGroupUnitOfWork>();

builder.Services.AddScoped<IDirectLRPRepository, DirectLRPRepository>();
builder.Services.AddScoped<IDirectLRPUnitOfWork, DirectLRPUnitOfWork>();

builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IGroupUnitOfWork, GroupUnitOfWork>();

builder.Services.AddScoped<ILaborRemunerationParametersRepository, LaborRemunerationParametersRepository>();
builder.Services.AddScoped<ILaborRemunerationParametersUnitOfWork, LaborRemunerationParametersUnitOfWork>();

builder.Services.AddScoped<ILaborRemunerationParametersValueRepository, LaborRemunerationParametersValueRepository>();
builder.Services.AddScoped<ILaborRemunerationParametersValueUnitOfWork, LaborRemunerationParametersValueUnitOfWork>();

builder.Services.AddScoped<IPayrollConceptRepository, PayrollConceptRepository>();
builder.Services.AddScoped<IPayrollConceptUnitOfWork, PayrollConceptUnitOfWork>();
builder.Services.AddScoped<IPayrollSettlementRepository, PayrollSettlementRepository>();
builder.Services.AddScoped<IPayrollSettlementUnitOfWork, PayrollSettlementUnitOfWork>();

builder.Services.AddScoped<ILaborRemunerationParametersOtherValueRepository, LaborRemunerationParametersOtherValueRepository>();
builder.Services.AddScoped<ILaborRemunerationParametersOtherValueUnitOfWork, LaborRemunerationParametersOtherValueUnitOfWork>();

// Normatives Repositories
builder.Services.AddScoped<INormativeRepository, NormativeRepository>();
builder.Services.AddScoped<INormativeChapterRepository, NormativeChapterRepository>();
builder.Services.AddScoped<INormativeArticleRepository, NormativeArticleRepository>();

// Normatives UnitOfWork
builder.Services.AddScoped<INormativeUnitOfWork, NormativeUnitOfWork>();
builder.Services.AddScoped<INormativeChapterUnitOfWork, NormativeChapterUnitOfWork>();
builder.Services.AddScoped<INormativeArticleUnitOfWork, NormativeArticleUnitOfWork>();

builder.Services.AddScoped<IDirectLRPVRepository, DirectLRPVRepository>();
builder.Services.AddScoped<IDirectLRPVUnitOfWork, DirectLRPVUnitOfWork>(); 
builder.Services.AddScoped<IDirectPayrollConceptRepository, DirectPayrollConceptRepository>();
builder.Services.AddScoped<IDirectPayrollConceptUnitOfWork, DirectPayrollConceptUnitOfWork>(); 
builder.Services.AddScoped<IDirectPayrollSettlementRepository, DirectPayrollSettlementRepository>();
builder.Services.AddScoped<IDirectPayrollSettlementUnitOfWork, DirectPayrollSettlementUnitOfWork>(); 
builder.Services.AddScoped<IDirectOVRepository, DirectOVRepository>();
builder.Services.AddScoped<IDirectOVUnitOfWork, DirectOVUnitOfWork>(); 
builder.Services.AddScoped<IDirectOVCRepository, DirectOVCRepository>();
builder.Services.AddScoped<IDirectOVCUnitOfWork, DirectOVCUnitOfWork>(); 
builder.Services.AddScoped<IDirectLRPOVRepository, DirectLRPOVRepository>();
builder.Services.AddScoped<IDirectLRPOVUnitOfWork, DirectLRPOVUnitOfWork>(); 
        builder.Services.AddScoped<IFacebookNewsItemRepository, FacebookNewsItemRepository>();
        builder.Services.AddScoped<IFacebookNewsItemUnitOfWork, FacebookNewsItemUnitOfWork>(); 
        builder.Services.AddScoped<ISupportRequestRepository, SupportRequestRepository>();
        builder.Services.AddScoped<ISupportRequestUnitOfWork, SupportRequestUnitOfWork>(); 



builder.Services.AddScoped<IMailHelper, MailHelper>();

builder.Services.AddIdentity<User, IdentityRole>(x =>
{
    x.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
    x.SignIn.RequireConfirmedEmail = true;
    x.User.RequireUniqueEmail = true;
    x.Password.RequireDigit = false;
    x.Password.RequiredUniqueChars = 0;
    x.Password.RequireLowercase = true;
    x.Password.RequireNonAlphanumeric = true;
    x.Password.RequireUppercase = true;
    x.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    x.Lockout.MaxFailedAccessAttempts = 3;
    x.Lockout.AllowedForNewUsers = true;
    x.Password.RequiredLength = 8;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddUserValidator<CustomEmailValidator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(x => x.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = false,
    ValidateAudience = false,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(builder.Configuration["jwMBELtKey"]!)),
    ClockSkew = TimeSpan.Zero
});

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.AddLocalization(option => option.ResourcesPath = "Resources");

var app = builder.Build();

SeedDataAsync(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.UseDeveloperExceptionPage();
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseFileServer();

app.MapControllers();

app.Run();

//static async Task SeedDataAsync(WebApplication app)
//{
//    await using var scope = app.Services.CreateAsyncScope();

//    var seedDb = scope.ServiceProvider.GetRequiredService<SeedDb>();

//    await seedDb.SeedAsync();
//}

void SeedDataAsync(WebApplication app)
{
    var scopedFactory = app.Services.GetService<IServiceScopeFactory>();
    using var scope = scopedFactory!.CreateScope();
    var service = scope.ServiceProvider.GetService<SeedDb>();
    service!.SeedAsync().Wait();
}