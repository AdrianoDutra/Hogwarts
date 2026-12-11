using Hogwarts.Data.Mapping;
using Hogwarts.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hogwarts.Data.Context
{
    public class MyContext : DbContext
    {
        // O DbSet expõe a tabela "Character". Antes se chamava "Users",
        // o que não tinha relação com a entidade e confundia qualquer leitura do código.
        public DbSet<CharacterEntity> Characters { get; set; }

        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CharacterMapping());
        }
    }
}
