
using cook_back.Data;
using cook_back.DTOs.IngridientDTOs;
using cook_back.DTOs.RecipieDTOs;
using cook_back.Models;
using Microsoft.EntityFrameworkCore;

namespace cook_back.Services
{
    public class RecipieService : IRecipieService
    {
        private readonly AppDbContext _context;

        public RecipieService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RecipieResponse>> GetAll()
        {
            var recipies = await _context.Recipies
                .Include(r => r.Author)
                .Include(r => r.Ingridients)
                .Select(r => new RecipieResponse
                {
                    Id = r.Id,
                    Title = r.Title,
                    Description = r.Description,
                    AuthorId = r.AuthorId,
                    AuthorName = r.Author.Name,
                    Ingridients = r.Ingridients
                        .Select(i => new IngridientResponse
                        {
                            Id = i.Id,
                            Name = i.Name
                        }).ToList()
                })
                .ToListAsync();

            return recipies;
        }

        public async Task<RecipieResponse> GetById(int id)
        {
            var recipie = await _context.Recipies
                .Include(r => r.Author)
                .Include(r => r.Ingridients)
                .Select(r => new RecipieResponse
                {
                    Id = r.Id,
                    Title = r.Title,
                    Description = r.Description,
                    AuthorId = r.AuthorId,
                    AuthorName = r.Author.Name,
                    Ingridients = r.Ingridients.Select(i => new IngridientResponse
                    {
                        Id = i.Id,
                        Name = i.Name
                    }).ToList()
                })
                .FirstOrDefaultAsync(r => r.Id == id);
            if (recipie is null)
            {
                return null;
            }

            return recipie;
        }

        public async Task<Recipie> Create(RecipieCreateRequest recipieData, int callingUserId)
        {
            var ingridients = await _context.Ingridients.Where(i => recipieData.IngridientNames.Contains(i.Name)).ToListAsync();

            var newRecipie = new Recipie(recipieData.Title, recipieData.Description, callingUserId, ingridients);

            await _context.AddAsync(newRecipie);
            _context.SaveChanges();
            return newRecipie;

        }

        public async Task<bool?> Delete(int id)
        {
            var recipie = await _context.Recipies.FindAsync(id);
            if (recipie is null)
            {
                return null;
            }
            _context.Remove(recipie);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
