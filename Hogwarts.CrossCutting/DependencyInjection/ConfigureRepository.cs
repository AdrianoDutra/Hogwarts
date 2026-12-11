using Hogwarts.Data.Context;
using Hogwarts.Data.Repository;
using Hogwarts.Domain.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Hogwarts.CrossCutting.DependencyInjection
{
    public class ConfigureRepository
    {
        /// <summary>
        /// Registra repositórios e o DbContext.
        /// A conexão vem da variável de ambiente CONNECTION. Quando ela não existe
        /// (ambiente de teste, que injeta um banco em memória), o DbContext não é
        /// registrado aqui — o Startup/TestServer registra o provedor de teste.
        /// </summary>
        public static void ConfigureDependenciesRepository(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            serviceCollection.AddScoped<ICharacterRepository, CharacterRepository>();

            var connectionString = Environment.GetEnvironmentVariable("CONNECTION");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return;
            }

            serviceCollection.AddDbContext<MyContext>(
                options => options.UseSqlServer(connectionString));
        }

        /// <summary>
        /// Falha cedo (na subida) quando não há conexão nem banco registrado.
        /// </summary>
        public static void GarantirBancoConfigurado(IServiceCollection serviceCollection)
        {
            var temConexao = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("CONNECTION"));

            if (!temConexao)
            {
                throw new InvalidOperationException(
                    "A variável de ambiente CONNECTION não foi definida. " +
                    "Ex.: export CONNECTION=\"Server=localhost;Initial Catalog=dbhogwarts;User ID=sa;Password=***\"");
            }
        }
    }
}
