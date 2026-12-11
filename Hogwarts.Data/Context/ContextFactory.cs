using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Hogwarts.Data.Context
{
    /// <summary>
    /// Usado apenas pelo `dotnet ef` em tempo de design (geração de migrations).
    /// A string de conexão vem da variável de ambiente CONNECTION, nunca do código.
    ///
    ///   export CONNECTION="Server=localhost;Initial Catalog=dbhogwarts;User ID=sa;Password=***"
    ///   dotnet ef migrations add NomeDaMigration --project Hogwarts.Data
    ///   dotnet ef database update --project Hogwarts.Data
    /// </summary>
    public class ContextFactory : IDesignTimeDbContextFactory<MyContext>
    {
        public MyContext CreateDbContext(string[] args)
        {
            var connectionString = System.Environment.GetEnvironmentVariable("CONNECTION");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new System.InvalidOperationException(
                    "Defina a variável de ambiente CONNECTION antes de rodar os comandos do dotnet ef. " +
                    "Ex.: export CONNECTION=\"Server=localhost;Initial Catalog=dbhogwarts;User ID=sa;Password=***\"");
            }

            var optionsBuilder = new DbContextOptionsBuilder<MyContext>();
            optionsBuilder.UseSqlServer(connectionString);
            return new MyContext(optionsBuilder.Options);
        }
    }
}
