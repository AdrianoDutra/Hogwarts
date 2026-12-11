using Hogwarts.Domain.Dtos;
using Hogwarts.Domain.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Hogwarts.Application.Controllers
{
    /// <summary>
    /// CRUD de personagens de Hogwarts.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class CharacterController : ControllerBase
    {
        private readonly ICharacterService _service;

        public CharacterController(ICharacterService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista os personagens de uma casa.
        /// </summary>
        /// <param name="house">Id da casa (GUID). Ex.: 1760529f-6d51-4cb1-bcb1-25087fce5bde</param>
        [HttpGet("GetAllCharacterHouse/house={house}")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<ActionResult> GetAllCharacterHouse(string house)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                return Ok(await _service.GetAllCharacterHouse(house));
            }
            catch (ArgumentException e)
            {
                return StatusCode(500, e.Message);
            }
        }

        /// <summary>
        /// Busca um personagem pelo id.
        /// </summary>
        [HttpGet]
        [Route("{id}", Name = "GetWithId")]
        [ProducesResponseType(typeof(CharacterResultDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> Get(Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var resultado = await _service.Get(id);

                // Antes a API devolvia 200 com um DTO vazio quando o id não existia,
                // o que faz o cliente achar que o recurso existe.
                if (resultado == null || resultado.id == Guid.Empty)
                {
                    return NotFound(new { mensagem = "Personagem não encontrado.", id });
                }

                return Ok(resultado);
            }
            catch (ArgumentException e)
            {
                return StatusCode(500, e.Message);
            }
        }

        /// <summary>
        /// Cadastra um personagem.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(CharacterResultDto), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult> Post([FromBody] CharacterInsertDto character)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.Post(character);

                if (result == null)
                {
                    return BadRequest();
                }

                return Created(new Uri(Url.Link("GetWithId", new { id = result.id })), result);
            }
            catch (ArgumentException e)
            {
                return StatusCode(500, e.Message);
            }
        }

        /// <summary>
        /// Atualiza um personagem existente.
        /// </summary>
        [HttpPut]
        [ProducesResponseType(typeof(CharacterResultDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> Put([FromBody] CharacterUpdateDto character)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.Put(character);

                if (result == null)
                {
                    return NotFound(new { mensagem = "Personagem não encontrado para atualizar.", id = character.id });
                }

                return Ok(result);
            }
            catch (ArgumentException e)
            {
                return StatusCode(500, e.Message);
            }
        }

        /// <summary>
        /// Remove um personagem. Devolve 404 quando o id não existe.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var removido = await _service.Delete(id);

                if (!removido)
                {
                    return NotFound(new { mensagem = "Personagem não encontrado para remover.", id });
                }

                return Ok(removido);
            }
            catch (ArgumentException e)
            {
                return StatusCode(500, e.Message);
            }
        }
    }
}
