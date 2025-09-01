using Microsoft.EntityFrameworkCore;
using HMSProject.Data;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Define a CORS policy ---
// This is the *exact string name* for your CORS policy.
// It must match the string used in the [EnableCors("PolicyName")] attribute.
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add all dev frontend origins you might use
var allowedOrigins = new[]
{
    "http://localhost:3000",
    "https://localhost:3000",
    "http://localhost:5173",
    "https://localhost:5173",
    "http://127.0.0.1:3000",
    "http://127.0.0.1:5173"
};

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins, policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
        // .AllowCredentials(); // Only uncomment if you are sending cookies or authorization headers that require credentials
    });
});

// --- 2. Add services for API Controllers ---
builder.Services.AddControllers();

// Add PostgreSQL DbContext (assuming you've configured UseNpgsql correctly in your project)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- 3. Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// --- 4. Apply the CORS policy (must be before UseAuthorization and MapControllers) ---
app.UseCors(MyAllowSpecificOrigins); // Apply the policy using its name

app.UseAuthorization();

// --- 5. Map the API controllers ---
app.MapControllers();

// --- 6. Redirect root to Swagger ---
app.MapGet("/", () => Results.Redirect("/swagger"))
   .WithMetadata(new Microsoft.AspNetCore.Mvc.RouteAttribute(""));

app.Run();