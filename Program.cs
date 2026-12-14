using liidimittari.Components;
using liidimittari.Models;
using liidimittari.Services;
using Microsoft.EntityFrameworkCore;

namespace liidimittari
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddScoped<CustomerStore>();
            builder.Services.AddScoped<UiLanguageService>();
            builder.Services.AddScoped<NotificationService>();
            builder.Services.AddEasyAuthentication();

            var isAppService = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID"));
            var connectionString = DatabaseStartup.ResolveConnectionString(builder, isAppService);

            builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseSqlite(connectionString));

            //This is for later, remember to add the Microsoft.EntityFrameworkCore.SqlServer package
            //builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseSqlServer(connectionString));

            var app = builder.Build();

            await DatabaseStartup.InitializeAsync(app, isAppService);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
