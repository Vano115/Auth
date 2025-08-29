using Auth.Mapping;
using Auth.Middleware;
using Auth.Models.Db.Context;
using Auth.Models.Db.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Auth
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            string connection = Configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<AuthContext>(options => options.UseSqlServer(connection), ServiceLifetime.Singleton);

            var mapConfig = new MapperConfiguration(v => v.AddProfile(new MappingProfile()));

            IMapper mapper = mapConfig.CreateMapper();

            services.AddSingleton(mapper);

            services.AddSingleton<Middleware.ILogger, Logger>();
            services.AddSingleton<IUserRepository, UserRepository>();
            services.AddControllers();
            services.AddOpenApiDocument();

            // Добавление аутентификации по печенькам
            services.AddAuthentication(
                options => options.DefaultScheme ="Cookies")
                .AddCookie("Cookies", 
                options => options.Events = new Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationEvents
                {
                    OnRedirectToLogin = redirectContext =>
                    {
                        redirectContext.HttpContext.Response.StatusCode = 401;
                        return Task.CompletedTask;
                    }
                });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                // Add OpenAPI 3.0 document serving middleware
                // Available at: http://localhost:<port>/swagger/v1/swagger.json
                app.UseOpenApi();

                // Add web UIs to interact with the document
                // Available at: http://localhost:<port>/swagger
                app.UseSwaggerUi(); // UseSwaggerUI Protected by if (env.IsDevelopment())
            }

            app.UseLogMiddleware();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => 
            endpoints.MapControllers());
        }

    }

    public static class LogMiddlewareExtensions
    {
        public static IApplicationBuilder UseLogMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LogMiddleware>();
        }
    }
}
