using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Muresan_Alexandru_Lab2.Data;

const string ConnectionStringName = "Muresan_Alexandru_Lab2Context";
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName) 
    ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' not found.");

builder.Services.AddDbContext<Muresan_Alexandru_Lab2Context>(options => options.UseSqlServer(connectionString));

builder.Services.AddDbContext<LibraryIdentityContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString(ConnectionStringName) 
    ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' not found.")));

builder.Services.AddDefaultIdentity<ApplicationUser>(
    options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<LibraryIdentityContext>();

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
