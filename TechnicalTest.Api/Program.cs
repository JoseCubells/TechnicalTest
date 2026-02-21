using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Persistence;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Application.Users.Commands;
using TechnicalTest.Application.Addresses.Commands;
using TechnicalTest.Application.Currencies.Commands;
using TechnicalTest.Application.CurrencyConversion;
using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);

// ==============================
// DbContext (SQLite)
// ==============================
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));


// ==============================
// Password Hasher
// ==============================
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// ==============================
// FluentValidation
// ==============================
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserCommandValidator>();

// ==============================
// Swagger
// ==============================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ==============================
// Swagger Middleware
// ==============================
app.UseSwagger();
app.UseSwaggerUI();

// ==============================
// API KEY Middleware
// ==============================
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/swagger"))
    {
        await next();
        return;
    }

    var configuredKey = builder.Configuration["ApiKey"];
    var requestKey = context.Request.Headers["X-API-KEY"].FirstOrDefault();

    if (string.IsNullOrWhiteSpace(requestKey) || requestKey != configuredKey)
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Unauthorized");
        return;
    }

    await next();
});

// ==============================
// Health
// ==============================
app.MapGet("/health", () => Results.Ok("OK"));


// ========================================================
// USERS CRUD
// ========================================================

// POST /users
app.MapPost("/users", async (
    CreateUserCommand command,
    IValidator<CreateUserCommand> validator,
    IPasswordHasher<User> hasher,
    AppDbContext db) =>
{
    var validation = await validator.ValidateAsync(command);
    if (!validation.IsValid)
        return Results.BadRequest(validation.Errors);

    var email = command.Email.Trim().ToLowerInvariant();

    var emailExists = await db.Users.AnyAsync(u => u.Email.ToLower() == email);
    if (emailExists)
        return Results.BadRequest("Email already exists");

    var user = new User
    {
        Name = command.Name.Trim(),
        Email = email,
        IsActive = true
    };

    //Hash the password before saving
    user.Password = hasher.HashPassword(user, command.Password);

    db.Users.Add(user);
    await db.SaveChangesAsync();

    return Results.Created($"/users/{user.Id}", new
    {
        user.Id,
        user.Name,
        user.Email,
        user.IsActive
    });
});
// GET /users
app.MapGet("/users", async (bool? isActive, AppDbContext db) =>
{
    var query = db.Users.AsNoTracking().AsQueryable();

    if (isActive.HasValue)
        query = query.Where(u => u.IsActive == isActive.Value);

    var users = await query
        .Select(u => new { u.Id, u.Name, u.Email, u.IsActive })
        .ToListAsync();

    return Results.Ok(users);
});

// GET /users/{id}
app.MapGet("/users/{id:int}", async (int id, AppDbContext db) =>
{
    var user = await db.Users.AsNoTracking()
        .Where(u => u.Id == id)
        .Select(u => new { u.Id, u.Name, u.Email, u.IsActive })
        .FirstOrDefaultAsync();

    return user is null ? Results.NotFound() : Results.Ok(user);
});

// PUT /users/{id}
app.MapPut("/users/{id:int}", async (
    int id,
    UpdateUserCommand command,
    IValidator<UpdateUserCommand> validator,
    AppDbContext db) =>
{
    var validation = await validator.ValidateAsync(command);
    if (!validation.IsValid)
        return Results.BadRequest(validation.Errors);

    var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id);
    if (user is null)
        return Results.NotFound();

    var emailInUse = await db.Users.AnyAsync(u => u.Email == command.Email && u.Id != id);
    if (emailInUse)
        return Results.BadRequest("Email already exists");

    user.Name = command.Name;
    user.Email = command.Email;
    user.IsActive = command.IsActive;

    await db.SaveChangesAsync();

    return Results.Ok(new { user.Id, user.Name, user.Email, user.IsActive });
});

// DELETE /users/{id}
app.MapDelete("/users/{id:int}", async (int id, AppDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id);
    if (user is null)
        return Results.NotFound();

    db.Users.Remove(user);
    await db.SaveChangesAsync();

    return Results.NoContent();
});


// ========================================================
// ADDRESSES CRUD (1:N)
// ========================================================

// POST /users/{userId}/addresses
app.MapPost("/users/{userId:int}/addresses", async (
    int userId,
    CreateAddressCommand command,
    IValidator<CreateAddressCommand> validator,
    AppDbContext db) =>
{
    var validation = await validator.ValidateAsync(command);
    if (!validation.IsValid)
        return Results.BadRequest(validation.Errors);

    var userExists = await db.Users.AnyAsync(u => u.Id == userId);
    if (!userExists)
        return Results.NotFound("User not found");

    var address = new Address
    {
        UserId = userId,
        Street = command.Street,
        City = command.City,
        Country = command.Country,
        ZipCode = command.ZipCode
    };

    db.Addresses.Add(address);
    await db.SaveChangesAsync();

    return Results.Created($"/addresses/{address.Id}", address);
});

// GET /users/{userId}/addresses
app.MapGet("/users/{userId:int}/addresses", async (
    int userId,
    AppDbContext db) =>
{
    var userExists = await db.Users.AnyAsync(u => u.Id == userId);
    if (!userExists)
        return Results.NotFound("User not found");

    var addresses = await db.Addresses
        .Where(a => a.UserId == userId)
        .AsNoTracking()
        .ToListAsync();

    return Results.Ok(addresses);
});

// PUT /addresses/{id}
app.MapPut("/addresses/{id:int}", async (
    int id,
    UpdateAddressCommand command,
    IValidator<UpdateAddressCommand> validator,
    AppDbContext db) =>
{
    var validation = await validator.ValidateAsync(command);
    if (!validation.IsValid)
        return Results.BadRequest(validation.Errors);

    var address = await db.Addresses.FirstOrDefaultAsync(a => a.Id == id);
    if (address is null)
        return Results.NotFound();

    address.Street = command.Street;
    address.City = command.City;
    address.Country = command.Country;
    address.ZipCode = command.ZipCode;

    await db.SaveChangesAsync();

    return Results.Ok(address);
});

// DELETE /addresses/{id}
app.MapDelete("/addresses/{id:int}", async (int id, AppDbContext db) =>
{
    var address = await db.Addresses.FirstOrDefaultAsync(a => a.Id == id);
    if (address is null)
        return Results.NotFound();

    db.Addresses.Remove(address);
    await db.SaveChangesAsync();

    return Results.NoContent();
});


// ========================================================
// CURRENCIES
// ========================================================

// GET /currencies
app.MapGet("/currencies", async (AppDbContext db) =>
{
    var currencies = await db.Currencies
        .AsNoTracking()
        .Select(c => new { c.Id, c.Code, c.Name, c.RateToBase })
        .ToListAsync();

    return Results.Ok(currencies);
});

// POST /currencies
app.MapPost("/currencies", async (
    CreateCurrencyCommand command,
    IValidator<CreateCurrencyCommand> validator,
    AppDbContext db) =>
{
    var validation = await validator.ValidateAsync(command);
    if (!validation.IsValid)
        return Results.BadRequest(validation.Errors);

    var code = command.Code.Trim().ToUpper();

    var exists = await db.Currencies.AnyAsync(c => c.Code == code);
    if (exists)
        return Results.BadRequest("Currency code already exists");

    var currency = new Currency
    {
        Code = code,
        Name = command.Name.Trim(),
        RateToBase = command.RateToBase
    };

    db.Currencies.Add(currency);
    await db.SaveChangesAsync();

    return Results.Created($"/currencies/{currency.Id}", currency);
});

// POST /currency/convert
app.MapPost("/currency/convert", async (
    ConvertCurrencyCommand command,
    IValidator<ConvertCurrencyCommand> validator,
    AppDbContext db) =>
{
    var validation = await validator.ValidateAsync(command);
    if (!validation.IsValid)
        return Results.BadRequest(validation.Errors);

    var fromCode = command.FromCurrencyCode.Trim().ToUpper();
    var toCode = command.ToCurrencyCode.Trim().ToUpper();

    var from = await db.Currencies.AsNoTracking()
        .FirstOrDefaultAsync(c => c.Code == fromCode);

    var to = await db.Currencies.AsNoTracking()
        .FirstOrDefaultAsync(c => c.Code == toCode);

    if (from is null || to is null)
        return Results.NotFound("Currency not found");

    var montoBase = command.Amount * from.RateToBase;
    var convertedAmount = montoBase / to.RateToBase;

    return Results.Ok(new
    {
        fromCurrency = from.Code,
        toCurrency = to.Code,
        originalAmount = command.Amount,
        convertedAmount
    });
});

app.Run();