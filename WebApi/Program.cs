
using Application.Common.Options;
using Application.Dtos.Finance;
using Application.Interface;
using Application.Interface.Repository.Booking;
using Application.Interface.Repository.Common;
using Application.Interface.Repository.Events;
using Application.Interface.Repository.GeoGraphy;
using Application.Interface.Repository.Inventory;
using Application.Interface.Repository.Price;
using Application.Interface.Repository.Profile;
using Application.Interface.Repository.Property;
using Application.Interface.Services;
using Application.Interface.Services.Booking;
using Application.Interface.Services.Common;
using Application.Interface.Services.Events;
using Application.Interface.Services.Finance;
using Application.Interface.Services.GeoGraphy;
using Application.Interface.Services.Inventory;
using Application.Interface.Services.Porfile;
using Application.Interface.Services.Price;
using Application.Interface.Services.Property;
using Application.Services.Pricing;
using Domain.Entity.Idnetity;
using FluentValidation;
using Infrastructure.Auth;
using Infrastructure.BackgroundJobs;
using Infrastructure.Emailing;
using Infrastructure.ExternalAuth;
using Infrastructure.Identity;
using Infrastructure.Persistence;
using Infrastructure.Repository.Booking;
using Infrastructure.Repository.Common;
using Infrastructure.Repository.Events;
using Infrastructure.Repository.Geography;
using Infrastructure.Repository.Inventory;
using Infrastructure.Repository.Price;
using Infrastructure.Repository.Pricing;
using Infrastructure.Repository.Profile;
using Infrastructure.Repository.Property;
using Infrastructure.Security;
using Infrastructure.Services;
using Infrastructure.Services.Booking;
using Infrastructure.Services.Events;
using Infrastructure.Services.Finance;
using Infrastructure.Services.Geography;
using Infrastructure.Services.Inventory;
using Infrastructure.Services.Price;
using Infrastructure.Services.Profile;
using Infrastructure.Services.Property;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Net;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using WebApi.Middleware;


var builder = WebApplication.CreateBuilder(args);

#region CONTROLLERS & API EXPLORER
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
#endregion

#region DATABASE CONFIGURATION
var connectionString = builder.Configuration.GetConnectionString("Con");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Database connection string 'Con' is missing.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<ApplicationDbContext>()
);
#endregion

#region FILE PATH CONFIGURATION
var webRoot = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
Directory.CreateDirectory(webRoot);
//builder.Services.AddSingleton<Application.Interface.Services.Common.IFileStorage>( new Infrastructure.Services.Common.LocalFileStorage(webRoot));
#endregion


#region IDENTITY CONFIGURATION
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredUniqueChars = 4;

    options.User.RequireUniqueEmail = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

builder.Services.Configure<PasswordHasherOptions>(o => o.IterationCount = 210_000);
#endregion

#region OPTIONS
builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<RegistrationSettings>()
    .Bind(builder.Configuration.GetSection(RegistrationSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<PasswordResetSettings>()
    .Bind(builder.Configuration.GetSection(PasswordResetSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.Configure<GoogleAuthSettings>(builder.Configuration.GetSection(GoogleAuthSettings.SectionName));
builder.Services.Configure<FacebookAuthSettings>(builder.Configuration.GetSection(FacebookAuthSettings.SectionName));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection(EmailSettings.SectionName));
builder.Services.Configure<RefreshCookieSettings>(builder.Configuration.GetSection(RefreshCookieSettings.SectionName));
#endregion

#region DEPENDENCY INJECTION
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<OtpHasher>();
// MediatR Registration
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(IAuthService).Assembly);
});
// FluentValidation Registration
builder.Services.AddValidatorsFromAssembly(
    typeof(IAuthService).Assembly
);


builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();

builder.Services.AddTransient<IExternalTokenValidator, GoogleTokenValidator>();
builder.Services.AddHttpClient<FacebookTokenValidator>(client =>
{
    client.BaseAddress = new Uri("https://graph.facebook.com/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddTransient<IExternalTokenValidator>(sp => sp.GetRequiredService<FacebookTokenValidator>());
builder.Services.AddScoped<IExternalAuthValidator, ExternalAuthValidator>();

var emailProvider = builder.Configuration["Email:Provider"] ?? "Smtp";
if (emailProvider.Equals("Console", StringComparison.OrdinalIgnoreCase))
{
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Email:Provider 'Console' prints OTPs to the log and is allowed only in Development.");

    builder.Services.AddSingleton<IAppEmailSender, ConsoleEmailSender>();
}
else
{
    builder.Services.AddSingleton<IAppEmailSender, SmtpEmailSender>();
}

builder.Services.AddHostedService<AuthCleanupService>();
builder.Services.AddScoped<IPasswordService,PasswordService>();
builder.Services.AddScoped<IGeographyRepository,GeographyRepository>();
builder.Services.AddScoped<IGeographyServices,GeographyServices>();
builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
// Inventory
builder.Services.AddScoped<IAccommodationTypeRepository, AccommodationTypeRepository>();
builder.Services.AddScoped<IAccommodationTypeService, AccommodationTypeService>();
builder.Services.AddScoped<IProfileUserRepository,ProfileUserRepository>();
builder.Services.AddScoped<IProfileUserServices,ProfileUserServices>();
builder.Services.AddScoped<IProfileVendorRepository,ProfileVendorRepository>();
builder.Services.AddScoped<IProfileVendorService,ProfileVendorServices>();
builder.Services.AddScoped<IPropertiesRepository,PropertiesRepository>();
builder.Services.AddScoped<IPropertiesServices,PropertiesServices>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IEventServices, EventServices>();
builder.Services.AddScoped<IAmenityRepository, AmenityRepository>();
builder.Services.AddScoped<IAmenityService, AmenityService>();
builder.Services.AddScoped<AccountNumberProtector>();


builder.Services.AddScoped<ICancellationPolicyRepository, CancellationPolicyRepository>();
builder.Services.AddScoped<ICancellationPolicyService, CancellationPolicyService>();
builder.Services.AddScoped<ICancellationPolicyRuleService, CancellationPolicyRuleService>(); 
builder.Services.AddScoped<IRatePlanRepository, RatePlanRepository>();
builder.Services.AddScoped<IRatePlanService, RatePlanService>();
builder.Services.AddScoped<IRatePlanDailyPriceService, RatePlanDailyPriceService>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IBookingGuestRepository, BookingGuestRepository>();
builder.Services.AddScoped<IBookingGuestService, BookingGuestService>();

#region Cloud Storage 
builder.Services.AddSingleton<Application.Interface.Services.Common.IFileStorage,CloudinaryFileStorage>();
#endregion

// ===============================
// BOOKING MODULE - REPOSITORIES
// ===============================

builder.Services.AddScoped<IBookingAllocationRepository, BookingAllocationRepository>();
builder.Services.AddScoped<IBookingCancellationRepository, BookingCancellationRepository>();
builder.Services.AddScoped<IBookingDocumentRepository, BookingDocumentRepository>();
builder.Services.AddScoped<IBookingItemNightRepository, BookingItemNightRepository>();
builder.Services.AddScoped<IBookingItemRepository, BookingItemRepository>();
builder.Services.AddScoped<IBookingStatusHistoryRepository, BookingStatusHistoryRepository>();

// Booking Unit Of Work
builder.Services.AddScoped<IBookingUnitOfWork>(sp =>
    sp.GetRequiredService<IBookingAllocationRepository>());

// ===============================
// BOOKING MODULE - SERVICES
// ===============================

builder.Services.AddScoped<IBookingAllocationService, BookingAllocationService>();
builder.Services.AddScoped<IBookingCancellationService, BookingCancellationService>();
builder.Services.AddScoped<IBookingDocumentService, BookingDocumentService>();
builder.Services.AddScoped<IBookingItemNightService, BookingItemNightService>();
builder.Services.AddScoped<IBookingItemService, BookingItemService>();
builder.Services.AddScoped<IBookingStatusHistoryService, BookingStatusHistoryService>();

// ===============================
// EVENT DATE RULE
// ===============================

builder.Services.AddScoped<IEventDateRuleRepository, EventDateRuleRepository>();
builder.Services.AddScoped<IEventDateRuleServices, EventDateRuleServices>();

// ===============================
// PROPERTY POLICY
// ===============================

builder.Services.AddScoped<IPropertyPolicyRepository, PropertyPolicyRepository>();
builder.Services.AddScoped<IPropertyPolicyService, PropertyPolicyService>();
#endregion

#region Finance DI


#region Finance
builder.Services.AddOptions<RazorpaySettings>()
    .Bind(builder.Configuration.GetSection(RazorpaySettings.SectionName))
    .Validate(s => !string.IsNullOrWhiteSpace(s.KeyId) && !string.IsNullOrWhiteSpace(s.KeySecret)
                   && !string.IsNullOrWhiteSpace(s.WebhookSecret), "Razorpay settings are missing.")
    .ValidateOnStart();

builder.Services.AddOptions<FinanceSettings>()
    .Bind(builder.Configuration.GetSection(FinanceSettings.SectionName))
    .Validate(s => s.SummaryTokenSecret.Length >= 32, "Finance:SummaryTokenSecret must be 32+ characters.")
    .Validate(s => s.DefaultCommissionPercent is >= 0 and <= 100 && s.CommissionGstPercent is >= 0 and <= 100,
        "Finance percentages are invalid.")
    .ValidateOnStart();

builder.Services.AddHttpClient<IPaymentGateway, RazorpayGateway>(client =>
{
    client.BaseAddress = new Uri("https://api.razorpay.com/v1/");
    client.Timeout = TimeSpan.FromSeconds(20);
});

builder.Services.AddScoped<LedgerPoster>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IRefundService, RefundService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<ILedgerService, LedgerService>();
builder.Services.AddScoped<ISettlementService, SettlementService>();
builder.Services.AddScoped<ICommissionService, CommissionService>();
builder.Services.AddScoped<IWebhookService, WebhookService>();
#endregion



#region GLOBAL EXCEPTION HANDLING
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
#endregion

#region JWT CONFIGURATION
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
                  ?? throw new InvalidOperationException("The 'Jwt' configuration section is missing.");

var signingKeyBytes = jwtSettings.GetSigningKeyBytes();

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer))
    throw new InvalidOperationException("Jwt:Issuer is missing.");
if (string.IsNullOrWhiteSpace(jwtSettings.Audience))
    throw new InvalidOperationException("Jwt:Audience is missing.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.SaveToken = false;
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(signingKeyBytes),
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },

            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = "sub",
            RoleClaimType = "role"
        };
    });
#endregion

#region AUTHORIZATION (secure by default)
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});
#endregion

#region CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Default", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
                  .WithExposedHeaders("Retry-After")
                  .AllowCredentials();
        }
    });
});
#endregion

#region RATE LIMITING
static string ClientKey(HttpContext http) => http.Connection.RemoteIpAddress?.ToString() ?? "unknown";

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, ct) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "Too Many Requests",
            Detail = "Too many requests. Please try again later."
        }, ct);
    };

    options.AddPolicy("auth-sensitive", http =>
        RateLimitPartition.GetFixedWindowLimiter(ClientKey(http), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    options.AddPolicy("auth-general", http =>
        RateLimitPartition.GetFixedWindowLimiter(ClientKey(http), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 60,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
        RateLimitPartition.GetFixedWindowLimiter(ClientKey(http), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 300,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});
#endregion

#region FORWARDED HEADERS
var knownProxies = builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? Array.Empty<string>();
if (knownProxies.Length > 0)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
        foreach (var proxy in knownProxies)
            options.KnownProxies.Add(IPAddress.Parse(proxy));
    });
}
#endregion

#region SWAGGER CONFIGURATION
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Raahitrip API",
        Version = "v1",
        Description = "Raahitrip Accommodation Booking Platform API"
    });

    options.AddSecurityDefinition(
        JwtBearerDefaults.AuthenticationScheme,
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = JwtBearerDefaults.AuthenticationScheme
                    }
                },
                Array.Empty<string>()
            }
        });
});
#endregion



builder.Services.AddScoped<IEventServices, EventServices>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IEventZoneRepository, EventZoneRepository>();
builder.Services.AddScoped<IEventZoneServices, EventZoneServices>();

builder.Services.AddScoped<
    IPropertyEventMappingRepository,
    PropertyEventMappingRepository>();

builder.Services.AddScoped<
    IPropertyEventMappingServices,
    PropertyEventMappingServices>();
#endregion
#region Inventory
builder.Services.AddScoped<
    IRoomTypeRepository,
    RoomTypeRepository>();

builder.Services.AddScoped<
    IRoomTypeService,
    RoomTypeService>();

builder.Services.AddScoped<
    IRoomTypeAmenityRepository,
    RoomTypeAmenityRepository>();

builder.Services.AddScoped<
    IRoomTypeAmenityService,
    RoomTypeAmenityService>();

builder.Services.AddScoped<
    IInventoryUnitRepository,
    InventoryUnitRepository>();

builder.Services.AddScoped<
    IInventoryUnitService,
    InventoryUnitService>();
builder.Services.AddScoped<
    IInventoryDailyRepository,
    InventoryDailyRepository>();

builder.Services.AddScoped<
    IInventoryDailyService,
    InventoryDailyService>();


builder.Services.AddScoped<
    IInventoryBlockRepository,
    InventoryBlockRepository>();

builder.Services.AddScoped<
    IInventoryBlockService,
    InventoryBlockService>();
builder.Services.AddScoped<
    IInventoryHoldRepository,
    InventoryHoldRepository>();

builder.Services.AddScoped<
    IInventoryHoldService,
    InventoryHoldService>();
builder.Services.AddScoped<
    IInventoryTransactionRepository,
    InventoryTransactionRepository>();

builder.Services.AddScoped<
    IInventoryTransactionService,
    InventoryTransactionService>();
#endregion
var app = builder.Build();

if (knownProxies.Length > 0)
{
    app.UseForwardedHeaders();
}

app.UseExceptionHandler();
app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/swagger"),
    swaggerApp =>
    {
        swaggerApp.Use(async (context, next) =>
        {
            context.Items["SkipAuthorization"] = true;
            await next();
        });
    });

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
    }
}

await IdentitySeeder.SeedAsync(app.Services, app.Configuration);


app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Raahitrip API v1");
    options.RoutePrefix = "swagger";
    options.DisplayRequestDuration();
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(webRoot)
});

app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "no-referrer";

    if (!app.Environment.IsDevelopment())
        headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";

    if (context.Request.Path.StartsWithSegments("/api"))
    {
        headers["Cache-Control"] = "no-store";
        headers["Pragma"] = "no-cache";
    }

    await next();
});

app.UseRouting();
app.UseCors("Default");
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();