using YourFinancer; // Для Startup.cs


Host.CreateDefaultBuilder(args) // Точка входа приложения
    .ConfigureWebHostDefaults(webBuilder =>
    {
        webBuilder.UseStartup<Startup>();
    }).Build().Run();