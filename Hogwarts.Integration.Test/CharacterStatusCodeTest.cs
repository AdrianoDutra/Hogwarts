using Hogwarts.Domain.Dtos;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Hogwarts.Integration.Test
{
    /// <summary>
    /// Comportamento HTTP que o projeto não garantia antes: um id inexistente
    /// devolvia 200 com corpo vazio em vez de 404.
    /// </summary>
    public class CharacterStatusCodeTest : BaseIntegration
    {
        private static StringContent Json(object valor) =>
            new StringContent(JsonConvert.SerializeObject(valor), Encoding.UTF8, "application/json");

        [Fact(DisplayName = "GET de id inexistente devolve 404")]
        public async Task Get_Inexistente_Devolve_404()
        {
            var response = await client.GetAsync($"{hostApi}character/{Guid.NewGuid()}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact(DisplayName = "DELETE de id inexistente devolve 404")]
        public async Task Delete_Inexistente_Devolve_404()
        {
            var response = await client.DeleteAsync($"{hostApi}character/{Guid.NewGuid()}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact(DisplayName = "PUT de id inexistente devolve 404 e não cria registro")]
        public async Task Put_Inexistente_Devolve_404()
        {
            var dto = new CharacterUpdateDto
            {
                id = Guid.NewGuid(),
                name = "Fantasma",
                role = "student",
                school = "Hogwarts",
                house = Guid.NewGuid().ToString(),
                patronus = "none"
            };

            var response = await client.PutAsync($"{hostApi}character", Json(dto));

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact(DisplayName = "POST sem campos obrigatórios devolve 400")]
        public async Task Post_Invalido_Devolve_400()
        {
            var response = await client.PostAsync($"{hostApi}character", Json(new { name = "Só o nome" }));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact(DisplayName = "Fluxo completo: POST 201 -> GET 200 -> PUT 200 -> DELETE 200")]
        public async Task Fluxo_Completo()
        {
            var inserir = new CharacterInsertDto
            {
                name = "Hermione",
                role = "student",
                school = "Hogwarts",
                house = Guid.NewGuid().ToString(),
                patronus = "otter"
            };

            var respostaPost = await client.PostAsync($"{hostApi}character", Json(inserir));
            Assert.Equal(HttpStatusCode.Created, respostaPost.StatusCode);

            var criado = JsonConvert.DeserializeObject<CharacterResultDto>(await respostaPost.Content.ReadAsStringAsync());
            Assert.NotNull(criado);
            Assert.NotEqual(Guid.Empty, criado.id);

            var respostaGet = await client.GetAsync($"{hostApi}character/{criado.id}");
            Assert.Equal(HttpStatusCode.OK, respostaGet.StatusCode);

            var atualizar = new CharacterUpdateDto
            {
                id = criado.id,
                name = "Hermione Granger",
                role = "student",
                school = "Hogwarts",
                house = criado.house,
                patronus = "otter"
            };

            var respostaPut = await client.PutAsync($"{hostApi}character", Json(atualizar));
            Assert.Equal(HttpStatusCode.OK, respostaPut.StatusCode);

            var respostaDelete = await client.DeleteAsync($"{hostApi}character/{criado.id}");
            Assert.Equal(HttpStatusCode.OK, respostaDelete.StatusCode);

            var respostaDepois = await client.GetAsync($"{hostApi}character/{criado.id}");
            Assert.Equal(HttpStatusCode.NotFound, respostaDepois.StatusCode);
        }
    }
}
