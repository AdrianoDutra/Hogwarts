using Hogwarts.Data.Context;
using Hogwarts.Data.Repository;
using Hogwarts.Domain.Entities;
using Hogwarts.Service.Services;
using Hogwarts.CrossCutting.Mapping;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Hogwarts.Data.Test
{
    /// <summary>
    /// Testes de comportamento que o repositório não tinha antes das correções.
    /// Rodam com InMemory, sem SQL Server.
    /// </summary>
    public class CharacterBehaviorTest
    {
        private static IMapper CriarMapper()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new DtoToEntity()));
            return config.CreateMapper();
        }

        private static MyContext CriarContexto(string nome)
        {
            var opcoes = new DbContextOptionsBuilder<MyContext>()
                .UseInMemoryDatabase(nome)
                .Options;
            return new MyContext(opcoes);
        }

        [Fact(DisplayName = "Update de um id inexistente devolve null (não inventa atualização)")]
        public async Task Update_Inexistente_Devolve_Null()
        {
            using var context = CriarContexto($"update_inexistente_{Guid.NewGuid():N}");
            var repository = new CharacterRepository(context);

            var entidadeFantasma = new CharacterEntity
            {
                id = Guid.NewGuid(),
                name = "Ninguém",
                role = "student",
                school = "Hogwarts",
                house = Guid.NewGuid().ToString(),
                patronus = "none"
            };

            var resultado = await repository.UpdateAsync(entidadeFantasma);

            Assert.Null(resultado);
        }

        [Fact(DisplayName = "Service.Get de id inexistente devolve null (e o controller responde 404)")]
        public async Task Service_Get_Inexistente_Devolve_Null()
        {
            using var context = CriarContexto($"service_get_{Guid.NewGuid():N}");
            var repository = new CharacterRepository(context);
            var service = new CharacterService(repository, CriarMapper());

            var resultado = await service.Get(Guid.NewGuid());

            Assert.Null(resultado);
        }

        [Fact(DisplayName = "Service.Put de id inexistente não cria registro novo")]
        public async Task Service_Put_Inexistente_Nao_Cria()
        {
            using var context = CriarContexto($"service_put_{Guid.NewGuid():N}");
            var repository = new CharacterRepository(context);
            var service = new CharacterService(repository, CriarMapper());

            var resultado = await service.Put(new Hogwarts.Domain.Dtos.CharacterUpdateDto
            {
                id = Guid.NewGuid(),
                name = "Fantasma",
                role = "student",
                school = "Hogwarts",
                house = Guid.NewGuid().ToString(),
                patronus = "none"
            });

            Assert.Null(resultado);
            Assert.Equal(0, await context.Characters.CountAsync());
        }

        [Fact(DisplayName = "Delete de id inexistente devolve false")]
        public async Task Delete_Inexistente_Devolve_False()
        {
            using var context = CriarContexto($"delete_{Guid.NewGuid():N}");
            var repository = new CharacterRepository(context);

            Assert.False(await repository.DeleteAsync(Guid.NewGuid()));
        }

        [Fact(DisplayName = "Insert gera id quando vem vazio")]
        public async Task Insert_Gera_Id()
        {
            using var context = CriarContexto($"insert_{Guid.NewGuid():N}");
            var repository = new CharacterRepository(context);

            var criado = await repository.InsertAsync(new CharacterEntity
            {
                name = "Harry",
                role = "student",
                school = "Hogwarts",
                house = Guid.NewGuid().ToString(),
                patronus = "stag"
            });

            Assert.NotEqual(Guid.Empty, criado.id);
            Assert.True(await repository.ExistAsync(criado.id));
        }
    }
}
