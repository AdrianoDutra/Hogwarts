using Hogwarts.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using Xunit;

namespace Hogwarts.Data.Test
{
    public abstract class BaseTest
    {
    }

    /// <summary>
    /// Banco em memória para os testes de repositório.
    ///
    /// Antes este fixture apontava para um SQL Server local ("Server=."), com usuário e
    /// senha escritos no código: o teste só passava em uma máquina com aquele servidor
    /// instalado, e as credenciais vazavam no repositório. Com InMemory o teste roda em
    /// qualquer lugar, sem serviço externo e sem segredo.
    /// </summary>
    public class DbTeste : IDisposable
    {
        private readonly string _nomeDoBanco = $"dbhogwarts_test_{Guid.NewGuid():N}";

        public ServiceProvider ServiceProvider { get; }

        public DbTeste()
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection.AddDbContext<MyContext>(opcoes =>
                opcoes.UseInMemoryDatabase(_nomeDoBanco), ServiceLifetime.Transient);

            ServiceProvider = serviceCollection.BuildServiceProvider();

            using var context = ServiceProvider.GetRequiredService<MyContext>();
            context.Database.EnsureCreated();
        }

        public void Dispose()
        {
            using var context = ServiceProvider.GetRequiredService<MyContext>();
            context.Database.EnsureDeleted();
        }
    }
}
