using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using GestionSalleSport.API.Data;
using GestionSalleSport.API.Filters;
using GestionSalleSport.API.Services;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<IgnoreClientModelStateFilter>();
        options.Filters.Add<SuppressModelStateInvalidFilterAttribute>();
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
        
        options.InvalidModelStateResponseFactory = context =>
        {
            Console.WriteLine("⚠⚠⚠ [InvalidModelStateResponseFactory] ATTENTION: Cette factory a été appelée malgré SuppressModelStateInvalidFilter = true!");
            Console.WriteLine($"[InvalidModelStateResponseFactory] Erreurs ModelState: {context.ModelState.ErrorCount}");
            Console.WriteLine($"[InvalidModelStateResponseFactory] Path: {context.HttpContext.Request.Path}");
            Console.WriteLine($"[InvalidModelStateResponseFactory] Method: {context.HttpContext.Request.Method}");
            
            context.ModelState.Clear();
            
            foreach (var kvp in context.ModelState)
            {
                if (kvp.Value?.Errors.Count > 0)
                {
                    foreach (var error in kvp.Value.Errors)
                    {
                        Console.WriteLine($"  - {kvp.Key}: {error.ErrorMessage ?? error.Exception?.Message}");
                    }
                }
            }
            
            Console.WriteLine("[InvalidModelStateResponseFactory] Retour de null - le contrôleur gérera la validation");
            return null!; // Supprimer l'avertissement - null est intentionnel ici
        };
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.UnknownTypeHandling = System.Text.Json.Serialization.JsonUnknownTypeHandling.JsonElement;
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Gestion Salle Sport API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddScoped<IJwtService, JwtService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer not configured");
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience not configured");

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
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Server=localhost;Port=3306;Database=GestionSalleSport;User=root;Password=;CharSet=utf8mb4;",
        new MySqlServerVersion(new Version(8, 0, 21)),
        mySqlOptions => mySqlOptions
            .EnableStringComparisonTranslations()
    ));

var app = builder.Build();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api") && (context.Request.Method == "POST" || context.Request.Method == "PUT"))
    {
        context.Request.EnableBuffering();
        var body = await new StreamReader(context.Request.Body, Encoding.UTF8).ReadToEndAsync();
        context.Request.Body.Position = 0;
        if (!string.IsNullOrEmpty(body))
        {
            Console.WriteLine($"=== Body reçu pour {context.Request.Path} ===");
            Console.WriteLine(body);
            
            if (context.Request.Path.StartsWithSegments("/api/Reservations", StringComparison.OrdinalIgnoreCase))
            {
                if (body.Contains("\"client\"", StringComparison.OrdinalIgnoreCase) || 
                    body.Contains("\"Client\"", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("⚠ ATTENTION: Le body contient 'client' ou 'Client' - cela ne devrait pas être envoyé!");
                }
            }
            
            Console.WriteLine("==========================================");
        }
    }
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Middleware pour gérer les exceptions et retourner du JSON
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        
        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        var exception = exceptionHandlerPathFeature?.Error;
        
        var errorResponse = new
        {
            message = "Une erreur interne s'est produite",
            error = exception?.Message,
            innerError = exception?.InnerException?.Message,
            type = exception?.GetType().Name
        };
        
        Console.WriteLine($"❌ [ExceptionHandler] Erreur non gérée: {exception?.Message}");
        Console.WriteLine($"   Type: {exception?.GetType().Name}");
        Console.WriteLine($"   Stack: {exception?.StackTrace}");
        
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(errorResponse));
    });
});

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/index.html"));

app.MapControllers();

_ = Task.Run(async () =>
{
    try
    {
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.EnsureCreatedAsync();
            Console.WriteLine("✓ Base de données initialisée avec succès");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ ERREUR lors de l'initialisation de la base de données:");
        Console.WriteLine($"   Message: {ex.Message}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"   Inner Exception: {ex.InnerException.Message}");
        }
        Console.WriteLine($"   Stack Trace: {ex.StackTrace}");
        Console.WriteLine($"   Chaîne de connexion: {builder.Configuration.GetConnectionString("DefaultConnection")}");
        Console.WriteLine("   Vérifiez que:");
        Console.WriteLine("   1. MySQL est démarré (service MySQL ou XAMPP/WAMP)");
        Console.WriteLine("   2. Le port 3306 est accessible");
        Console.WriteLine("   3. La base de données 'GestionSalleSport' existe (ou sera créée automatiquement)");
        Console.WriteLine("   4. L'utilisateur 'root' a les permissions nécessaires");
    }
});

app.Run();
