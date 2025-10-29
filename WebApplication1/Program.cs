using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.OptionsModel;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddSingleton<IMernisService, MerniceService>();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("connection"));
});

builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnoprstuvwxyz123456789.!_"; //Kullancýý adýný verirken olmasýný istediðim karakterler. Bunlar dýþýnda karakter kullanýmý olmayacaktýr. 
    options.Password.RequiredLength = 10; //Þifrede minimum 10 karakter olsun. 
    options.Password.RequireNonAlphanumeric = false; //Yýldýz soru iþareti gibi karakterler olmasýn.
    options.Password.RequireLowercase = true; //Küçük harf kullanmak þart.
    options.Password.RequireUppercase = true; // Büyük harf kullanmak þart. 
    options.Password.RequireDigit = true; //Þifrede rakam þart.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3); // Kullanýcý giriþ yaptýðýnda belli deneme sayýsýnda hatalý giriþ yaparsa 3 dakika boyunca kilit mekanizmasý devreye girer ve kullanýcý 3 dakika boyunca giriþ iþlemi yapamaz. 
    options.Lockout.MaxFailedAccessAttempts = 3;

}).AddEntityFrameworkStores<AppDbContext>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
