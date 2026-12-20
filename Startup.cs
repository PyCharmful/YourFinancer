using System;
using Microsoft.EntityFrameworkCore;
using Database;

namespace YourFinancer;

public class Startup
{
    // Для передачи базы данных
    private readonly IWebHostEnvironment _env;
    public Startup(IWebHostEnvironment env) => _env = env;
    /*эти строки просто дают классу Startup доступ к окружению приложения,
     а конкретно _env используется, чтобы построить правильный абсолютный путь к файлу SQLite.*/
    public void ConfigureServices(IServiceCollection services, IWebHostEnvironment env) // Зависимые сервисы
    {
        services.AddRazorPages(); // Добавление сервисов Razor Pages
        // Регистрация базы данных
        services.AddDbContext<FinancerContext>(options =>
            options.UseSqlite($"Data Source={Path.Combine(env.ContentRootPath, "Database", "Database", "financer.db")}"));
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    // Конвейер HTTP запросов и маршрутизацию конечных точек
    {
        if (!env.IsDevelopment())
        {
            app.UseHsts();
        }
        app.UseRouting(); // начало маршрутизации конечной точки
        app.UseHttpsRedirection();
        app.UseDefaultFiles(); // папка wwwroot
        app.UseStaticFiles();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapRazorPages();
        });
    }
}
