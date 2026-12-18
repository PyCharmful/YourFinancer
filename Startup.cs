using System;

namespace YourFinancer;

public class Startup
{
    public void ConfigureServices(IServiceCollection services) // Зависимые сервисы
    {
        services.AddRazorPages(); // Добавление сервисов Razor Pages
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
            endpoints.MapGet("/hello", () => "Hello World!");
        });
    }
}
