// Thay th? toàn b? n?i dung Program.cs
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models; // C?n thi?t cho IRepository<Student>

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// FIX: ??ng ký d?ch v? HttpContextAccessor
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ?? ??NG KÝ REPOSITORY PATTERN (Cá nhân 2)
// ?i?u này giúp Controller không c?n bi?t cách kh?i t?o StudentRepository
builder.Services.AddScoped<IRepository<Student>, StudentRepository>();

builder.Services.AddSession(
    options =>
    {
        // Th?i gian ch? Session
        options.IdleTimeout = TimeSpan.FromMinutes(20);
    }
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Th? t? quan tr?ng: Session ph?i ??ng tr??c Routing
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();