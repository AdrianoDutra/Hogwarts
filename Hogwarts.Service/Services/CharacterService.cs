using AutoMapper;
using Hogwarts.Domain.Dtos;
using Hogwarts.Domain.Entities;
using Hogwarts.Domain.Interfaces.Repository;
using Hogwarts.Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hogwarts.Service.Services
{
    public class CharacterService : ICharacterService
    {
        private readonly ICharacterRepository _repository;
        private readonly IMapper _mapper;

        public CharacterService(ICharacterRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<bool> Delete(Guid id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<CharacterResultDto> Get(Guid id)
        {
            var result = await _repository.SelectAsync(id);

            if (result == null)
            {
                return null;
            }

            return _mapper.Map<CharacterResultDto>(result);
        }

        public async Task<IEnumerable<CharacterResultDto>> GetAllCharacterHouse(string house)
        {
            var result = await _repository.SelectAllCharacterHouseAsync(house);
            return _mapper.Map<IEnumerable<CharacterResultDto>>(result);
        }

        public async Task<CharacterResultDto> Post(CharacterInsertDto character)
        {
            var entity = _mapper.Map<CharacterEntity>(character);

            // O Guid é gerado na camada de dados (InsertAsync); aqui garantimos que
            // um id enviado pelo cliente não sobrescreva um registro existente.
            entity.id = Guid.Empty;

            var result = await _repository.InsertAsync(entity);
            return _mapper.Map<CharacterResultDto>(result);
        }

        public async Task<CharacterResultDto> Put(CharacterUpdateDto character)
        {
            // Antes o mapper criava uma entidade sem checar se o id existia: um PUT
            // com id desconhecido devolvia o DTO do próprio corpo, como se tivesse
            // atualizado algo. Agora a atualização só acontece se a linha existir.
            var existente = await _repository.SelectAsync(character.id);

            if (existente == null)
            {
                return null;
            }

            var entity = _mapper.Map<CharacterEntity>(character);
            var result = await _repository.UpdateAsync(entity);

            if (result == null)
            {
                return null;
            }

            return _mapper.Map<CharacterResultDto>(result);
        }
    }
}
