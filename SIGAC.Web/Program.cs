using Microsoft.Data.SqlClient;
using SIGAC.Web.Data;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Repositories;
using SIGAC.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using SIGAC.Web.Models;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Antiforgery;
using SIGAC.Web.Grpc;
using SIGAC.Web.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor.
builder.Services.AddControllersWithViews();
builder.Services.AddGrpc();
builder.Services.AddSignalR();
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});
// Inyección de dependencias
builder.Services.AddSingleton<ConexionBD>();
// Módulo de socios
builder.Services.AddScoped<ISocioRepository, SocioRepository>();
builder.Services.AddScoped<ISocioService, SocioService>();
// Módulo de puestos
builder.Services.AddScoped<IPuestoRepository, PuestoRepository>();
builder.Services.AddScoped<IPuestoService, PuestoService>();
// MÓDULO DE CONCEPTOS DE COBRO
builder.Services.AddScoped<IConceptoCobroRepository, ConceptoCobroRepository>();
builder.Services.AddScoped<IConceptoCobroService, ConceptoCobroService>();
// MÓDULO DE USUARIOS
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
// SEGURIDAD Y CONTRASEÑAS
builder.Services.AddScoped<
    IPasswordHasher<Usuario>,
    PasswordHasher<Usuario>>();

builder.Services.AddScoped<UsuarioInicialService>();
// MÓDULO DE DEUDAS
builder.Services.AddScoped<IDeudaRepository, DeudaRepository>();
builder.Services.AddScoped<IDeudaService, DeudaService>();
// MÓDULO DE PAGOS
builder.Services.AddScoped<IPagoRepository, PagoRepository>();
builder.Services.AddScoped<IPagoService, PagoService>();
// MÓDULO DE REPORTES
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IReporteService, ReporteService>();
// NOTIFICACIONES EN TIEMPO REAL
builder.Services.AddScoped<INotificacionesService, NotificacionesService>();

// AUTENTICACIÓN MEDIANTE COOKIES
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Cuenta/Login";

        options.AccessDeniedPath = "/Cuenta/AccesoDenegado";

        options.Cookie.Name = "SIGAC.Auth";

        options.Cookie.HttpOnly = true;

        options.Cookie.SecurePolicy =
            CookieSecurePolicy.Always;

        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan =
            TimeSpan.FromMinutes(30);

        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = contexto =>
        {
            if (contexto.Request.Path.StartsWithSegments("/api") ||
                contexto.Request.Path.StartsWithSegments("/sigac.reportes.Reportes") ||
                contexto.Request.Path.StartsWithSegments("/hubs/notificaciones"))
            {
                contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            }
            else
            {
                contexto.Response.Redirect(contexto.RedirectUri);
            }

            return Task.CompletedTask;
        };

        options.Events.OnRedirectToAccessDenied = contexto =>
        {
            if (contexto.Request.Path.StartsWithSegments("/api") ||
                contexto.Request.Path.StartsWithSegments("/sigac.reportes.Reportes") ||
                contexto.Request.Path.StartsWithSegments("/hubs/notificaciones"))
            {
                contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            }
            else
            {
                contexto.Response.Redirect(contexto.RedirectUri);
            }

            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();
// SERVICIO DE AUTENTICACIÓN
builder.Services.AddScoped<
    IAutenticacionService,
    AutenticacionService>();

// LIMITACIÓN DE INTENTOS DE INICIO DE SESIÓN
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.AddPolicy("login", contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            contexto.Connection.RemoteIpAddress?.ToString()
                ?? "desconocido",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

var app = builder.Build();
// CREAR USUARIOS INICIALES EN DESARROLLO
if (app.Environment.IsDevelopment())
{
    await using var scope =
        app.Services.CreateAsyncScope();

    var inicializador = scope.ServiceProvider
        .GetRequiredService<UsuarioInicialService>();

    await inicializador.InicializarAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseGrpcWeb();
app.UseRateLimiter();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();
app.MapGrpcService<ReportesGrpcService>().EnableGrpcWeb();
app.MapHub<NotificacionesHub>("/hubs/notificaciones", opciones =>
{
    opciones.CloseOnAuthenticationExpiration = true;
});

// La API utiliza la sesión existente; las escrituras requieren este token.
app.MapGet("/api/antiforgery", (
    IAntiforgery antiforgery, HttpContext contexto) =>
{
    var tokens = antiforgery.GetAndStoreTokens(contexto);
    contexto.Response.Headers.CacheControl = "no-store";

    return Results.Ok(new
    {
        Token = tokens.RequestToken,
        Encabezado = tokens.HeaderName
    });
}).RequireAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Prueba de conexión con SQL Server
//if (app.Environment.IsDevelopment())
//{
//    app.MapGet("/prueba-conexion", async (ConexionBD db) =>
//    {
//        await using var conexion = db.ObtenerConexion();

//        await conexion.OpenAsync();

//        using var comando = new SqlCommand(
//            "SELECT COUNT(*) FROM dbo.Socio",
//            conexion
//        );

//        var total = await comando.ExecuteScalarAsync();

//        return Results.Ok(new
//        {
//            mensaje = "Conexión exitosa con BD_SIGAC",
//            totalSocios = total
//        });
//    });
//}

app.Run();
app.Run();
