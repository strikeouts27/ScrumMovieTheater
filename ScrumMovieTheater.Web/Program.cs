using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication;
using ScrumMovieTheater.Web.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

if (builder.Configuration["UseFakeDevLogin"].Equals("true", StringComparison.CurrentCultureIgnoreCase))
{
    builder.Services.AddAuthentication("DevelopmentScheme")
    .AddScheme<AuthenticationSchemeOptions, DevelopmentAuthHandler>("DevelopmentScheme", null);
    builder.Services.AddAuthorization();
}
else
{
    /* https://manage.auth0.com/dashboard/us/dev-iy52fklqvibb5b8m/applications/f8isqivRoiCb2ZckyBchJMRzzHXLFtPN/quickstart/webapp/aspnet-core */
    builder.Services.AddAuth0WebAppAuthentication(options =>
    {
        options.Domain = builder.Configuration["Auth0:Domain"];
        options.ClientId = builder.Configuration["Auth0:ClientId"];
        options.ClientSecret = builder.Configuration["Auth0:ClientSecret"];
    });
}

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
