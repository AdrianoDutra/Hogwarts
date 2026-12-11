using System;
using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Hogwarts.CrossCutting.Mapping;
using Hogwarts.Data.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Hogwarts.Integration.Test
{
    /// <summary>
    /// Sobe a API inteira em memória (TestServer), sem servidor web real.
    ///
    /// O banco é InMemory: antes este teste tentava conectar num SQL Server local
    /// ("Server=.") e por isso falhava em qualquer máquina sem aquele servidor —
    /// inclusive no CI. O teste exercita controller -> service -> repositório -> EF,
    /// que é o caminho que importa; o SQL Server real é coberto pelo teste de fumaça
    /// com Docker descrito no README.
    /// </summary>
    public abstract class BaseIntegration : IDisposable
    {
        public MyContext myContext { get; private set; }
        public HttpClient client { get; private set; }
        public IMapper mapper { get; set; }
        public string hostApi { get; set; }
        public HttpResponseMessage response { get; set; }

        public BaseIntegration()
        {
            hostApi = "http://localhost/api/";

            // O nome precisa ser fixo por instância do teste: se o Guid fosse gerado
            // dentro da lambda de opções, cada resolução de DbContext (cada requisição)
            // criaria um banco em memória diferente e o POST não seria visto pelo GET.
            var nomeDoBanco = $"integracao_{Guid.NewGuid():N}";

            var builder = new WebHostBuilder()
                .UseEnvironment("Testing")
                // Roda depois do ConfigureServices do Startup: aqui o DbContext
                // de teste substitui o de SQL Server.
                .ConfigureTestServices(servicos =>
                {
                    servicos.AddDbContext<MyContext>(opcoes =>
                        opcoes.UseInMemoryDatabase(nomeDoBanco));
                })
                .UseStartup<Startup>();

            var server = new TestServer(builder);

            myContext = server.Host.Services.GetRequiredService<MyContext>();
            myContext.Database.EnsureCreated();

            mapper = new AutoMapperFixture().GetMapper();

            client = server.CreateClient();
        }

        public static async Task<HttpResponseMessage> PostJsonAsync(object dataclass, string url, HttpClient client)
        {
            return await client.PostAsync(url,
                new StringContent(JsonConvert.SerializeObject(dataclass), System.Text.Encoding.UTF8, "application/json"));
        }

        public void Dispose()
        {
            myContext.Dispose();
            client.Dispose();
        }
    }

    public class AutoMapperFixture : IDisposable
    {
        public IMapper GetMapper()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new DtoToEntity()));
            return config.CreateMapper();
        }

        public void Dispose() { }
    }
}
