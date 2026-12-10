using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddAuthentication(CookieAutheticationDefaults.AuthenticationScheme).AddCookies
(
    opciones =>
    {
        opciones.CookieName = "UsuarioOriginal";
        opciones.HttpOnly = true;
        opciones.LoginPath = "/login";
        opciones.ExpireTimeSpan = TimeSpan.FromMinutes(120);
    }
);
   
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
