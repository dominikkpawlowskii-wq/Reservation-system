namespace ReservationServerLayer;

public partial class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                        .Enrich.FromLogContext()
                        .WriteTo.Console()
                        .CreateBootstrapLogger();

            Log.Information("Starting ASP .NET Core Web API!");

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSerilog((services, lc)=> lc
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console());
            // Add services to the container.
            InjectRepositories(builder.Services);
            InjectServices(builder.Services);
            InjectMappers(builder.Services);

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<ReservationsContext>(dbOption =>
            {
                SQLitePCL.Batteries.Init();

                dbOption.UseSqlite($@"{builder.Configuration.GetConnectionString("SQLiteConnectionString")}");
            });
            var SecretKey = builder.Configuration.GetSection("JwtSecurityKey").Value;

            var Issuer = builder.Configuration.GetSection("Issuer").Value;

            ConfigureServices(builder.Services, Issuer ?? "", SecretKey ?? "");

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static void ConfigureServices(IServiceCollection services, string Issuer, string secretKey)
    {
        JwtBearerOptions options(JwtBearerOptions jwtBearerOptions, string audience)
        {
            jwtBearerOptions.MapInboundClaims = false;
            jwtBearerOptions.RequireHttpsMetadata = false;
            jwtBearerOptions.SaveToken = true;
            jwtBearerOptions.TokenValidationParameters = new
            TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidIssuer = Issuer
            };
            if (audience == "access")
            {
                jwtBearerOptions.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Append("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            }
            return jwtBearerOptions;
        }
        services.AddAuthentication(configureOption =>
        {
            configureOption.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;
            configureOption.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer("access", jwtBearerOptions =>
        options(jwtBearerOptions, "access"))
        .AddJwtBearer("refresh", jwtBearerOptions =>
        options(jwtBearerOptions, "refresh"));
    }

    public static void InjectServices(IServiceCollection services)
    {
        services.AddScoped<IPaypalService, PaypalService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IAccountRefreshTokenSetOfClaimsService, AccountRefreshTokenSetOfClaimsService>();
        services.AddScoped<IRestaurantAddressService, RestaurantAddressService>();
        services.AddScoped<IRestaurantTableService, RestaurantTableService>();
        services.AddScoped<IRestaurantImageService, RestaurantImageService>();
        services.AddScoped<IRestaurantService, RestaurantService>();
    }
    public static void InjectRepositories(IServiceCollection services)
    {
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IAccountRefreshTokenSetOfClaimsRepository, AccountRefreshTokenSetOfClaimsRepository>();
        services.AddScoped<IRestaurantAddressRepository, RestaurantAddressRepository>();
        services.AddScoped<IRestaurantTableRepository, RestaurantTableRepository>();
        services.AddScoped<IRestaurantImageRepository, RestaurantImageRepository>();
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();
    }
    public static void InjectMappers(IServiceCollection services)
    {
        services.AddScoped<IAccountMapper, AccountMapper>();
        services.AddScoped<IReservationMapper, ReservationMapper>();
        services.AddScoped<IRestaurantMapper, RestaurantMapper>();
        services.AddScoped<IRestaurantAddressMapper, RestaurantAddressMapper>();
        services.AddScoped<IRestaurantImageMapper, RestaurantImageMapper>();
        services.AddScoped<IRestaurantTableMapper, RestaurantTableMapper>();
    }
}
