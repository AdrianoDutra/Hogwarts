using AutoMapper;
using Hogwarts.CrossCutting.DependencyInjection;
using Hogwarts.CrossCutting.Mapping;
using Hogwarts.Data.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Reflection;

namespace Hogwarts
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment environment)
        {
            Configuration = configuration;
            _environment = environment;
        }

        public IConfiguration Configuration { get; }

        public IWebHostEnvironment _environment { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureService.ConfigureDependenciesService(services);
            ConfigureRepository.ConfigureDependenciesRepository(services);

            // Sem CONNECTION, o DbContext não foi registrado: falha agora, na subida,
            // em vez de estourar um NullReference no meio de uma requisição.
            // O ambiente "Testing" injeta um banco em memória e está dispensado.
            if (!_environment.IsEnvironment("Testing"))
            {
                ConfigureRepository.GarantirBancoConfigurado(services);
            }

            services.AddControllers();

            services.AddSwaggerGen(opcoes =>
            {
                opcoes.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Hogwarts Characters API",
                    Description = "API REST de personagens de Hogwarts — CRUD em camadas (Domain, Data, Service, Application) com ASP.NET Core, Entity Framework Core e SQL Server.",
                    Contact = new OpenApiContact
                    {
                        Name = "Adriano Tiago Dutra",
                        Url = new Uri("https://github.com/AdrianoDutra")
                    }
                });

                // Inclui os comentários /// do XML no Swagger.
                var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
                if (File.Exists(xml))
                {
                    opcoes.IncludeXmlComments(xml);
                }
            });

            var config = new MapperConfiguration(cfg => cfg.AddProfile(new DtoToEntity()));
            services.AddSingleton<IMapper>(config.CreateMapper());
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSwagger();
            app.UseSwaggerUI(opcoes =>
            {
                opcoes.SwaggerEndpoint("/swagger/v1/swagger.json", "Hogwarts Characters API v1");
                opcoes.RoutePrefix = string.Empty;
            });

            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => endpoints.MapControllers());

            // Migrations automáticas só quando MIGRATION=APLICAR. Fora isso, o banco
            // é responsabilidade de quem opera: nada de alterar schema ao subir.
            if (string.Equals(Environment.GetEnvironmentVariable("MIGRATION"), "APLICAR", StringComparison.OrdinalIgnoreCase))
            {
                using var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
                using var context = scope.ServiceProvider.GetRequiredService<MyContext>();
                context.Database.Migrate();
            }
        }
    }
}
