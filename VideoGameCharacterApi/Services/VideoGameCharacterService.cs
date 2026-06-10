using Microsoft.EntityFrameworkCore;
using VideoGameCharacterApi.Data;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services
{
    public class VideoGameCharacterService(AppDbContext dbContext) : IVideoGameCharacterService
    {
        public async Task<CharacterResponseDto> AddCharacterAsync(CharacterCreateRequest character)
        {
            var newCharacter = new Character
            {
                Name = character.Name,
                Game = character.Game,
                Role = character.Role
            };
            dbContext.Characters.Add(newCharacter);
            await dbContext.SaveChangesAsync();
            return new CharacterResponseDto
            {
                Id = newCharacter.Id,
                Name = newCharacter.Name,
                Game = newCharacter.Game,
                Role = newCharacter.Role
            };
        }

        public async Task<bool> DeleteCharacterAsync(int id)
        {
            var characterToDelete = await dbContext.Characters.FindAsync(id);
            if (characterToDelete is null) return false;

            dbContext.Characters.Remove(characterToDelete);
            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<List<CharacterResponseDto>> GetAllCharactersAsync()
            => await dbContext.Characters
                .Select(c => new CharacterResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,      
                    Game = c.Game,
                    Role = c.Role
                })
                .ToListAsync();

        public async Task<CharacterResponseDto?> GetCharacterByIdAsync(int id)
        {
            var result = await dbContext.Characters
                .Where(c => c.Id == id)
                .Select(c => new CharacterResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Game = c.Game,
                    Role = c.Role
                })
                .FirstOrDefaultAsync();

            return result;
        }

        public async Task<bool> UpdateCharacterAsync(int id, CharacterUpdateRequest character)
        {
            var existingCharacter = await dbContext.Characters.FindAsync(id);
            if (existingCharacter is null) return false;

            existingCharacter.Name = character.Name;
            existingCharacter.Role = character.Role;
            existingCharacter.Game = character.Game;

            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}
