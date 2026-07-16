using E_commerce.BAL;
using E_commerce.DAL;
using E_commerce.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<AuthBAL>(); 
builder.Services.AddScoped<CategoryBAL>();  
builder.Services.AddScoped<UOMBAL>();     
builder.Services.AddScoped<BrandBAL>();  
builder.Services.AddScoped<UserBAL>();    
builder.Services.AddScoped<UserDAL>();
builder.Services.AddScoped<ProductBAL>();
builder.Services.AddScoped<ProductDAL>();
builder.Services.AddScoped<CartBAL>();
builder.Services.AddScoped<AddressBAL>();
builder.Services.AddScoped<PaymentBAL>();
builder.Services.AddScoped<EmailService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Login";
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}")
	.WithStaticAssets();


app.Run();
