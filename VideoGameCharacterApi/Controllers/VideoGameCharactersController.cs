using Microsoft.AspNetCore.Mvc;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;
using VideoGameCharacterApi.Services;

namespace VideoGameCharacterApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGameCharactersController(IVideoGameCharacterService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<CharacterResponseDto>>> GetCharacters()
            => Ok(await service.GetAllCharactersAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<CharacterResponseDto?>> GetCharacter(int id)
        {
            var character = await service.GetCharacterByIdAsync(id);
            return character is null ? NotFound("Character with given ID not found") : Ok(character);
        }

        [HttpPost]
        public async Task<ActionResult<CharacterResponseDto>> AddCharacter(CharacterCreateRequest character)
        {
            var createdCharacter = await service.AddCharacterAsync(character);
            return CreatedAtAction(nameof(GetCharacter), new { id = createdCharacter.Id }, createdCharacter);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateCharacter(int id, CharacterUpdateRequest character)
        {
            var updateResult = await service.UpdateCharacterAsync(id, character);
            return updateResult ? NoContent() : NotFound("Character with given ID not found");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteCharacter(int id)
        {
            var deleteResult = await service.DeleteCharacterAsync(id);
            return deleteResult ? NoContent() : NotFound("Character with given ID not found");
        }
    }
}
