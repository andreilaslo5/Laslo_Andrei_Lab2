using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Laslo_Andrei_Lab2.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Adăugăm serviciile de pagini Razor
builder.Services.AddRazorPages();

// Contextul aplicației principale (Books, Authors, Categories, Borrowings etc.)
// Înlocuim SQL Server cu SQLite
builder.Services.AddDbContext<Laslo_Andrei_Lab2Context>(options =>
    options.UseSqlite("Data Source=Laslo_Andrei_Lab2.db"));

// Contextul pentru Identity (autentificare utilizatori)
// Tot cu SQLite, dar folosim un fișier separat pentru claritate
builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlite("Data Source=LibraryIdentity.db"));

// Adăugăm serviciile de Identity (login, înregistrare etc.)
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
        options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<LibraryIdentityContext>();

var app = builder.Build();

// Configurarea pipeline-ului HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
