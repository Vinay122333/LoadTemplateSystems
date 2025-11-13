using LoadTemplateSystems.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add MVC views + controllers
builder.Services.AddControllersWithViews();

// Add API controllers
builder.Services.AddControllers();

// Razor pages (if used)
builder.Services.AddRazorPages();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Allow local testing from browser/postman
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllDev", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "LoadTemplateSystems API v1");
        c.RoutePrefix = "swagger"; // browse swagger at /swagger
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowAllDev");

app.UseAuthorization();

//
// 🟢 MOST IMPORTANT FIX
// MVC routing MUST come BEFORE API and Razor pages
//
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=LoadTemplates}/{action=Index}/{id?}"
);

// API endpoints
app.MapControllers();

// Razor Pages (only used if you have any)
app.MapRazorPages();

app.Run();
