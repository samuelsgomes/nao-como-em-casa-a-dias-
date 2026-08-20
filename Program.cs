using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Exercicios_Mvc.Data;

var builder = WebApplication.CreateBuilder(args);

// SQL Server + Identity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexaoPadrao")
    ));

builder.Services.AddDefaultIdentity<IdentityUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Rota específica para Alunos
app.MapControllerRoute(
    name: "alunos",
    pattern: "Alunos/{action=Index}/{id?}",
    defaults: new { controller = "Alunos" });

// Rota padrão
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();