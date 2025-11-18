using LogiTrack;
using LogiTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LogiTrack API",
        Version = "v1",
        Description = "Order Management System for LogiTrack - A logistics software platform"
    });

    // Add JWT Authentication to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and your JWT token.\n\nExample: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[] {}
        }
    });
});

// Register DbContext for dependency injection with SQLite
builder.Services.AddDbContext<LogiTrackContext>(options =>
    options.UseSqlite("Data Source=logitrack.db"));

// Configure ASP.NET Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings (can be adjusted for production)
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<LogiTrackContext>()
.AddDefaultTokenProviders();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
var issuer = jwtSettings["Issuer"] ?? "LogiTrackAPI";
var audience = jwtSettings["Audience"] ?? "LogiTrackClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// Add In-Memory Caching (Part 4)
builder.Services.AddMemoryCache();

// Register controllers
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// ============================================
// Step 5: Seed and Test the Database
// ============================================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LogiTrackContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    
    // Ensure database is created
    context.Database.EnsureCreated();
    
    // Seed roles
    if (!await roleManager.RoleExistsAsync("Manager"))
    {
        await roleManager.CreateAsync(new IdentityRole("Manager"));
        Console.WriteLine("✓ Manager role created");
    }
    if (!await roleManager.RoleExistsAsync("Employee"))
    {
        await roleManager.CreateAsync(new IdentityRole("Employee"));
        Console.WriteLine("✓ Employee role created");
    }
    
    // Add test inventory item if none exist
    if (!context.InventoryItems.Any())
    {
        var item = new InventoryItem
        {
            Name = "Pallet Jack",
            Quantity = 12,
            Location = "Warehouse A"
        };
        context.InventoryItems.Add(item);
        
        var item2 = new InventoryItem
        {
            Name = "Forklift",
            Quantity = 5,
            Location = "Warehouse B"
        };
        context.InventoryItems.Add(item2);
        
        context.SaveChanges();
        Console.WriteLine("✓ Test inventory items added to database");
    }

    // Display all inventory items
    Console.WriteLine("\n--- Inventory Items ---");
    foreach (var item in context.InventoryItems)
    {
        item.DisplayInfo();
    }

    // Test Order functionality
    Console.WriteLine("\n--- Testing Order Functionality ---");
    
    // Create a new order
    var order = new Order
    {
        CustomerName = "Samir",
        DatePlaced = new DateTime(2025, 4, 5)
    };

    // Get items from database to add to order
    var items = context.InventoryItems.ToList();
    if (items.Count >= 2)
    {
        order.AddItem(items[0]);
        order.AddItem(items[1]);
    }

    Console.WriteLine($"✓ Created order and added {order.ItemList.Count} items");
    Console.WriteLine(order.GetOrderSummary());

    // Test removing an item
    if (order.ItemList.Any())
    {
        int itemIdToRemove = order.ItemList[0].ItemId;
        order.RemoveItem(itemIdToRemove);
        Console.WriteLine($"✓ Removed item {itemIdToRemove} from order");
        Console.WriteLine($"Updated: {order.GetOrderSummary()}");
    }

    // Save order to database
    if (!context.Orders.Any())
    {
        context.Orders.Add(order);
        context.SaveChanges();
        Console.WriteLine("✓ Order saved to database");
    }

    // Display all orders
    Console.WriteLine("\n--- All Orders ---");
    foreach (var o in context.Orders.Include(o => o.ItemList))
    {
        Console.WriteLine(o.GetOrderSummary());
        foreach (var item in o.ItemList)
        {
            Console.WriteLine($"  - {item.Name} (Qty: {item.Quantity})");
        }
    }
}

Console.WriteLine("\n✓ Database testing complete!\n");

// Map controller routes
app.MapControllers();
app.Run();
