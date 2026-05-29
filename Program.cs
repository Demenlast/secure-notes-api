using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SecureNotesApi.Dtos;
using SecureNotesApi.Models;
using SecureNotesApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DataStore>();
builder.Services.AddSingleton<TokenService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "";
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Secure Notes API",
        Version = "v1",
        Description = "Small learning API with JWT authentication and private notes."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Write: Bearer your_token_here",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        message = "Secure Notes API is running",
        testUser = "denis",
        testPassword = "12345"
    });
});

app.MapPost("/auth/login", Login);

app.MapPost("/auth/refresh-token", RefreshToken);

app.MapGet("/notes/private", GetPrivateNotes)
    .RequireAuthorization();

app.MapPost("/notes/private", CreatePrivateNote)
    .RequireAuthorization();

app.Run();

static IResult Login(
    LoginRequest request,
    DataStore store,
    TokenService tokenService)
{
    var user = store.Users.FirstOrDefault(u =>
        u.Username == request.Username &&
        u.Password == request.Password);

    if (user == null)
        return Results.Unauthorized();

    var accessToken = tokenService.CreateAccessToken(user);
    var refreshToken = tokenService.CreateRefreshToken();

    user.RefreshToken = refreshToken;
    user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);

    return Results.Ok(new AuthResponse(accessToken, refreshToken));
}

static IResult RefreshToken(
    RefreshTokenRequest request,
    DataStore store,
    TokenService tokenService)
{
    var user = store.Users.FirstOrDefault(u =>
        u.RefreshToken == request.RefreshToken);

    if (user == null)
        return Results.Unauthorized();

    if (user.RefreshTokenExpiresAt < DateTime.UtcNow)
        return Results.Unauthorized();

    var newAccessToken = tokenService.CreateAccessToken(user);
    var newRefreshToken = tokenService.CreateRefreshToken();

    user.RefreshToken = newRefreshToken;
    user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);

    return Results.Ok(new AuthResponse(newAccessToken, newRefreshToken));
}

static IResult GetPrivateNotes(
    ClaimsPrincipal user,
    DataStore store)
{
    var username = user.FindFirstValue(ClaimTypes.Name);

    if (string.IsNullOrWhiteSpace(username))
        return Results.Unauthorized();

    var notes = store.Notes
        .Where(n => n.OwnerUsername == username)
        .OrderByDescending(n => n.CreatedAt)
        .ToList();

    return Results.Ok(notes);
}

static IResult CreatePrivateNote(
    CreateNoteRequest request,
    ClaimsPrincipal user,
    DataStore store)
{
    var username = user.FindFirstValue(ClaimTypes.Name);

    if (string.IsNullOrWhiteSpace(username))
        return Results.Unauthorized();

    if (string.IsNullOrWhiteSpace(request.Text))
        return Results.BadRequest("Note text cannot be empty.");

    var note = new Note
    {
        Id = store.GetNextNoteId(),
        OwnerUsername = username,
        Text = request.Text.Trim(),
        CreatedAt = DateTime.UtcNow
    };

    store.Notes.Add(note);

    return Results.Created($"/notes/private/{note.Id}", note);
}