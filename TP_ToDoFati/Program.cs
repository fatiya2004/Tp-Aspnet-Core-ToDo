using TP_ToDoFati.Filtres;
using TP_ToDoFati.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configuration Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Services personnalisés
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ILoggingService, LoggingService>();
builder.Services.AddScoped<ISessionManagerService, SessionManagerService>();
builder.Services.AddScoped<IThemeService, ThemeService>();
builder.Services.AddSingleton<ITodoStorageService, TodoStorageService>(); // NOUVEAU

// Filtres
builder.Services.AddScoped<AuthenticationFilter>();
builder.Services.AddScoped<LoggingFilter>();
builder.Services.AddScoped<ThemeFilter>();
builder.Services.AddScoped<LastDisconnectionFilter>();

// Ajouter le filtre ThemeFilter globalement
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ThemeFilter>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// IMPORTANT : Session doit être avant Authorization
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();