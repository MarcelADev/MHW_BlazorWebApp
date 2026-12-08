using MHWApp.Api.Data;
using MHWApp.Api.Endpoint;
using MHWApp.Api.Hubs;
using MHWApp.Api.Provider;
using MHWApp.Library.DTO;
using MHWApp.Library.DTO.Identity;
using MHWApp.Library.Enums;
using MHWApp.Library.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json.Serialization;
using static MHWApp.Library.StaticVariables;
using static MHWApp.Api.Endpoint.GenericEndpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

#region CUSTOM CODE
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var enableRegister = builder.Configuration.GetValue<bool>("EnableRegister");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Configure app cookie
//
// The default values, which are appropriate for hosting the Backend and
// BlazorWasmAuth apps on the same domain, are Lax and SameAsRequest. 
// For more information on these settings, see:
// https://learn.microsoft.com/aspnet/core/blazor/security/webassembly/standalone-with-identity#cross-domain-hosting-same-site-configuration

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// configure authorization
builder.Services.AddAuthorizationBuilder();

// add identity and opt-in to endpoints
builder.Services.AddIdentity<Player, IdentityRole<int>>(options => 
    {
        // password requirements
        options.Password.RequireDigit = (bool)PASSWORD_REQUIREMENTS["RequireDigit"];
        options.Password.RequireLowercase = (bool)PASSWORD_REQUIREMENTS["RequireLowercase"];
        options.Password.RequireUppercase = (bool)PASSWORD_REQUIREMENTS["RequireUppercase"];
        options.Password.RequireNonAlphanumeric = (bool)PASSWORD_REQUIREMENTS["RequireNonAlphanumeric"];
        options.Password.RequiredLength = (int)PASSWORD_REQUIREMENTS["RequiredLength"];
        options.Password.RequiredUniqueChars = (int)PASSWORD_REQUIREMENTS["RequiredUniqueChars"];
        // username requirements
        options.User.AllowedUserNameCharacters = ALLOWED_USERNAME_CHARACTERS;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// add a CORS policy for the client
builder.Services.AddCors(
    options => options.AddPolicy(
        "wasm",
        policy => policy.WithOrigins([builder.Configuration["BackendUrl"] ?? "https://localhost:5001",
            builder.Configuration["FrontendUrl"] ?? "https://localhost:5002"])
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()));


// JSON Serialization ignores cylces
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(
    options => options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles
);

// add services to the container
builder.Services.AddEndpointsApiExplorer();

// add NSwag services
builder.Services.AddOpenApiDocument();

// add SignalR services
builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        // JSON Serialization ignores cylces also for SignalR
        options.PayloadSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.PayloadSerializerOptions.WriteIndented = true;
    });

// SignalR uses this service automatically, behind the scenes
builder.Services.AddSingleton<IUserIdProvider, NameIdentifierUserIdProvider>();

builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        ["application/octet-stream"]);
});

#endregion

var app = builder.Build();

// Use Response Compression Middleware at the top of the processing pipeline's configuration
app.UseResponseCompression();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseOpenApi();
    app.UseSwaggerUi();
}

// create routes for the identity endpoints
//app.MapIdentityApi<Player>();

// activate the CORS policy
app.UseCors("wasm");

// Enable authentication and authorization after CORS Middleware
// processing (UseCors) in case the Authorization Middleware tries
// to initiate a challenge before the CORS Middleware has a chance
// to set the appropriate headers.
app.UseAuthentication();
app.UseAuthorization();

#region Register
if (enableRegister)
{
    app.MapPost("/register", async (HttpContext httpContext, UserManager<Player> userManager, IdentityDTO dto) =>
    {
        if (Equals(dto.UserName.ToLower(), "prime vu"))
        {
            return Results.Problem(
                title: "Prime Vu",
                detail: $"The username '{dto.UserName}' can not be assigned. It is achieved.",
                statusCode: StatusCodes.Status409Conflict
            );
        }

        if (BANNED_NAMES.Contains(dto.UserName.Replace(" ", "").ToLower()))
        {
            return Results.Problem(
                title: "Username not allowed",
                detail: $"The username '{dto.UserName}' is not permitted.",
                statusCode: StatusCodes.Status409Conflict
            );
        }

        var existingUser = await userManager.FindByNameAsync(dto.UserName);

        if (existingUser is not null)
        {
            return Results.Problem(
                title: "Username already taken",
                detail: $"The username '{dto.UserName}' is already in use.",
                statusCode: StatusCodes.Status409Conflict
            );
        }

        var player = new Player
        {
            UserName = dto.UserName,
            IsApproved = false
        };

        var result = await userManager.CreateAsync(player, dto.Password);

        return result.Succeeded ? Results.NoContent() : Results.BadRequest();
    });
}
#endregion

#region Login
app.MapPost("/login", async (
    HttpContext httpContext,
    [FromServices] SignInManager<Player> signInManager,
    [FromServices] UserManager<Player> userManager,
    [FromBody] IdentityDTO dto) =>
{
    var user = await userManager.FindByNameAsync(dto.UserName);
    if (user is null) return Results.Conflict();    // same HttpStatusCode for unknown user as for wrong password

    if (!user.IsApproved) return Results.Unauthorized();

    var result = await signInManager.PasswordSignInAsync(user, dto.Password, false, false);
    if (result.Succeeded)
    {
        return Results.Ok(); // Das Cookie wird automatisch gesetzt
    }
    else
    {
        return Results.Conflict();  // same HttpStatusCode for unknown user as for wrong password
    }
});
#endregion

#region Endpoint: Logout
// provide an endpoint to clear the cookie for logout
//
// For more information on the logout endpoint and antiforgery, see:
// https://learn.microsoft.com/aspnet/core/blazor/security/webassembly/standalone-with-identity#antiforgery-support
app.MapPost("/logout", async ([FromServices] SignInManager<Player> signInManager, [FromBody] object empty) =>
{
    if (empty is not null)
    {
        await signInManager.SignOutAsync();

        return Results.Ok();
    }

    return Results.Unauthorized();
}).RequireAuthorization();
#endregion

#region User Info
app.MapGet("/manage/info", (ClaimsPrincipal user) =>
{
    if (user.Identity is not null && user.Identity.IsAuthenticated)
    {
        var name = user.Identity.Name ?? "";
        var claims = user.Claims
            .ToDictionary(c => c.Type, c => c.Value);

        return TypedResults.Ok(new
        {
            Email = name,
            Claims = claims
        });
    }

    return Results.Unauthorized();
}).RequireAuthorization();

app.MapGet("/preferred-color-scheme", async (ClaimsPrincipal user, UserManager<Player> userManager) =>
{
    if (user?.Identity?.IsAuthenticated != true)
        return Results.Unauthorized();

    var dbUser = await userManager.GetUserAsync(user);

    if (dbUser == null)
        return Results.Unauthorized();

    return Results.Ok(dbUser.PreferredColorScheme);

}).RequireAuthorization();

app.MapPost("/preferred-color-scheme", async (ClaimsPrincipal user, UserManager<Player> userManager, ColorScheme newScheme) =>
{
    if (user?.Identity?.IsAuthenticated != true)
        return Results.Unauthorized();

    var dbUser = await userManager.GetUserAsync(user);

    if (dbUser == null)
        return Results.Unauthorized();

    // Update the preferred color scheme
    dbUser.PreferredColorScheme = newScheme;

    // Save changes to the database
    var result = await userManager.UpdateAsync(dbUser);
    if (!result.Succeeded)
        return Results.Problem("Failed to update preferred color scheme.");

    return Results.Ok(dbUser.PreferredColorScheme);
}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));
#endregion

app.UseHttpsRedirection();

#region Endpoint: Roles
// provide an endpoint for user roles
app.MapGet("/roles", (ClaimsPrincipal user) =>
{
    if (user.Identity is not null && user.Identity.IsAuthenticated)
    {
        var identity = (ClaimsIdentity)user.Identity;
        var roles = identity.FindAll(identity.RoleClaimType)
            .Select(c =>
                new
                {
                    c.Issuer,
                    c.OriginalIssuer,
                    c.Type,
                    c.Value,
                    c.ValueType
                });

        return TypedResults.Json(roles);
    }

    return Results.Unauthorized();
}).RequireAuthorization();
#endregion

#region Endpoint: Images old

app.MapGet("/images/{fileName}", async (AppDbContext dbContext, IWebHostEnvironment webHostEnvironment, ClaimsPrincipal user, string fileName) =>
{
    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
    if (userIdClaim == null) return Results.Unauthorized();

    string path = Path.Combine(webHostEnvironment.ContentRootPath, "Images", fileName);

    if (!File.Exists(path)) return Results.NotFound("File not found");

    byte[] imageBytes = await File.ReadAllBytesAsync(path);
    string base64String = Convert.ToBase64String(imageBytes);

    return Results.Ok(base64String);
}).RequireAuthorization();

//TODO fix or confirm endpoint security

#endregion

#region Endpoint: Session old

app.MapGet("/sessions", async (AppDbContext dbContext, ClaimsPrincipal user) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is not { Value: var userId }) return Results.Unauthorized();
    var playerId = int.Parse(userId);

    var sessions = await dbContext.Sessions
        .Where(s => s.Hunters.Any(h => h.UserId == playerId))
        .ToListAsync();
    return Results.Ok(sessions);
}).RequireAuthorization();

app.MapPost("/sessions", async (AppDbContext dbContext, ClaimsPrincipal user, SessionCreateDTO dto) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is not { Value: var userId }) return Results.Unauthorized();

    await dbContext.Sessions.AddAsync(dto.NewSession);
    await dbContext.SaveChangesAsync();

    await dbContext.Hunters.AddAsync(new Hunter
    {
        UserId = int.Parse(userId),
        SessionId = dto.NewSession.Id,
        WeaponTypeId = await dbContext.WeaponTypes.Select(w => w.Id).FirstOrDefaultAsync()
    });
    await dbContext.SaveChangesAsync();
    return Results.Created($"/sessions/{dto.NewSession.Id}", dto.NewSession);
}).RequireAuthorization();

app.MapPut("/sessions/{id}", async (AppDbContext dbContext, ClaimsPrincipal user, int id, SessionUpdateDTO dto) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
    var session = await dbContext.Sessions.FindAsync(id);
    if (session is null) return Results.NotFound();

    session.Name = dto.UpdatedSession.Name;
    session.Date = dto.UpdatedSession.Date;
    session.DayCount = dto.UpdatedSession.DayCount;
    session.MaxDays = dto.UpdatedSession.MaxDays;
    await dbContext.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization();

app.MapDelete("/sessions/{id}", async (AppDbContext dbContext, ClaimsPrincipal user, int id) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
    var session = await dbContext.Sessions.FindAsync(id);
    if (session is null) return Results.NotFound();

    dbContext.Sessions.Remove(session);
    await dbContext.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization();

#endregion

#region Endpoint: Player Old

app.MapGet("/players", async (AppDbContext dbContext, ClaimsPrincipal user) =>
{
    var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);
    if (userIdClaim == null)
    {
        return Results.Unauthorized();
    }

    var playerId = int.Parse(userIdClaim.Value);

    var players = await dbContext.Players.Where(p => p.Id != playerId).ToListAsync();

    return Results.Ok(players);
}
);

#endregion

#region Endpoint: Category old

app.MapGet("/categories", async (AppDbContext dbContext, ClaimsPrincipal user) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();

    var categories = await dbContext.Categories
        .Include(c => c.Monster)
        .Include(c => c.MiscCategory)
        .Include(c => c.ArmorSet)
        .ThenInclude(a => a!.Bonus)
        .ToListAsync();

    return Results.Ok(categories);
}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

app.MapPost("/categories", async (AppDbContext dbContext, ClaimsPrincipal user, IHubContext<DataBaseUpdatesHub> hubContext, CategoryCreateDTO dto) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
    if (await dbContext.Categories.AnyAsync(c => c.Name == dto.NewCategory.Name)) return Results.Conflict();

    var category = dto.NewCategory;
    await dbContext.Categories.AddAsync(category);
    await dbContext.SaveChangesAsync();

    switch (category.Type)
    {
        case CategoryType.Monster:
            await dbContext.Monsters.AddAsync(new Monster { CategoryId = category.Id });
            break;
        case CategoryType.Miscellaneous:
            await dbContext.MiscCategories.AddAsync(new MiscCategory { CategoryId = category.Id });
            break;
        case CategoryType.ArmorSet:
            await dbContext.ArmorSets.AddAsync(new ArmorSet { CategoryId = category.Id });
            break;
    }

    await dbContext.SaveChangesAsync();
    await hubContext.Clients.All.SendAsync("ReceiveNewCategory", category);
    return Results.Created($"/categories/{category.Id}", category);
}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

app.MapPut("/categories/{id}", async (AppDbContext dbContext, ClaimsPrincipal user, Category updatedCategory, int id) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
    var category = await dbContext.Categories.FindAsync(id);
    if (category is null) return Results.NotFound();

    category.Name = updatedCategory.Name;
    category.DisplayOrder = updatedCategory.DisplayOrder;
    await dbContext.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

app.MapDelete("/categories/{id}", async (AppDbContext dbContext, ClaimsPrincipal user, int id) =>
{
    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
    var category = await dbContext.Categories.FindAsync(id);
    if (category is null) return Results.NotFound();

    dbContext.Categories.Remove(category);
    await dbContext.SaveChangesAsync();
    return Results.NoContent();
}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

#endregion

#region Endpoint: Game Extension old

//app.MapGet("/gameextensions", async (AppDbContext dbContext, ClaimsPrincipal user) =>
//{
//    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
//    return Results.Ok(await dbContext.GameExtensions
//        .Include(e => e.Categories).ThenInclude(x => x.Category)
//        .ToListAsync());
//}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

//app.MapPost("/gameextensions", async (AppDbContext dbContext, ClaimsPrincipal user, GameExtension extension) =>
//{
//    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
//    if (await dbContext.GameExtensions.AnyAsync(e => e.Name == extension.Name)) return Results.Conflict();

//    await dbContext.GameExtensions.AddAsync(extension);
//    await dbContext.SaveChangesAsync();
//    return Results.Created($"/gameextensions/{extension.Id}", extension);
//}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

//app.MapPost("/gameextensions/{gameExtensionId:int}/categories/{categoryId:int}", async (AppDbContext dbContext, ClaimsPrincipal user, int gameExtensionId, int categoryId) =>
//{
//    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
//    if (!await dbContext.GameExtensions.AnyAsync(e => e.Id == gameExtensionId) ||
//        !await dbContext.Categories.AnyAsync(c => c.Id == categoryId)) return Results.NotFound();
//    if (await dbContext.GameExtensionCategories.AnyAsync(x => x.GameExtensionId == gameExtensionId && x.CategoryId == categoryId)) return Results.Conflict();

//    await dbContext.GameExtensionCategories.AddAsync(new GameExtensionCategory
//    {
//        GameExtensionId = gameExtensionId,
//        CategoryId = categoryId
//    });
//    await dbContext.SaveChangesAsync();
//    return Results.Created($"/gameextensions/{gameExtensionId}/categories/{categoryId}", null);
//}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

//app.MapDelete("/gameextensions/{gameExtensionId:int}/categories/{categoryId:int}", async (AppDbContext dbContext, ClaimsPrincipal user, int gameExtensionId, int categoryId) =>
//{
//    if (user.FindFirst(ClaimTypes.NameIdentifier) is null) return Results.Unauthorized();
//    var relation = await dbContext.GameExtensionCategories.FindAsync(gameExtensionId, categoryId);
//    if (relation is null) return Results.NotFound();

//    dbContext.GameExtensionCategories.Remove(relation);
//    await dbContext.SaveChangesAsync();
//    return Results.NoContent();
//}).RequireAuthorization(policy => policy.RequireRole("Master", "Admin"));

#endregion

#region:  Generic Endpoints

// Generic endpoints for GameExtension
app.MapGetGenericList("/gameextensions", db => db.GameExtensions, "Master", "Admin");
app.MapGetGenericById("/gameextensions/{id:int}", db => db.GameExtensions, "Master", "Admin");
app.MapPostGeneric("/gameextensions", db => db.GameExtensions, "Master", "Admin");
app.MapPutGeneric("/gameextensions/{id:int}", db => db.GameExtensions, "Master", "Admin");
app.MapDeleteGeneric("/gameextensions/{id:int}", db => db.GameExtensions, "Master", "Admin");

// Generic endpoints for BaseMonsterMaterial
app.MapGetGenericList("/basemonstermaterials", db => db.BaseMonsterMaterials, "Master", "Admin");

#endregion

#region Endpoint: Weatherforecast
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");
#endregion

#region Endpoint: Hubs
// Add an endpoint for the hub immediately before the line that runs the app (app.Run();):
app.MapHub<ChatHub>("/chathub");

app.MapHub<DataBaseUpdatesHub>("/databaseupdateshub");

#endregion

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

// example form model
class FormModel
{
    public string Message { get; set; } = string.Empty;
}