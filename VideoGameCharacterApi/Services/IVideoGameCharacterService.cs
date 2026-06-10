using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services
{
    public interface IVideoGameCharacterService
    {
        Task<List<CharacterResponseDto>> GetAllCharactersAsync();
        Task<CharacterResponseDto?> GetCharacterByIdAsync(int id);
        Task<CharacterResponseDto> AddCharacterAsync(CharacterCreateRequest character);
        Task<bool> UpdateCharacterAsync(int id, CharacterUpdateRequest character);
        Task<bool> DeleteCharacterAsync(int id);
    }
}