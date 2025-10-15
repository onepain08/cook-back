using cook_back.Data;
using cook_back.DTOs.IngridientDTOs;
using cook_back.Models;
using Microsoft.EntityFrameworkCore;

namespace cook_back.Services
{
    public class IngridientService : IIngridientService
    {
        private readonly AppDbContext _context;

        public IngridientService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task<IEnumerable<IngridientResponse>> GetAll()
        {
            var allIngridients = await _context.Ingridients
                                            .Select(i => new IngridientResponse
                                            {
                                                Id = i.Id,
                                                Name = i.Name,
                                            }
                                            )
                                            .ToListAsync();
            return allIngridients;
        }

        public async Task<IngridientResponse?> Add(IngridientRequest ingridientRequest)
        {
            bool exists = await _context.Ingridients.AnyAsync(i => i.Name == ingridientRequest.Name);
            if (exists)
            {
                return null;
            }
            var newIngridient = await _context.Ingridients.AddAsync(new Ingridient(ingridientRequest.Name));
            await _context.SaveChangesAsync();

            return new IngridientResponse { Id = newIngridient.Entity.Id, Name = newIngridient.Entity.Name };
        }

        public async Task<IngridientResponse?> Edit(IngridientEditDTO ingridientRequest)
        {
            var ingridient = await _context.Ingridients.FirstOrDefaultAsync(i => i.Name == ingridientRequest.Name);

            if (ingridient == null)
            {
                return null;
            }

            ingridient.Name = ingridientRequest.NewName;
            await _context.SaveChangesAsync();


            return new IngridientResponse { Id = ingridient.Id, Name = ingridient.Name };

        }

        public async Task<List<Ingridient>> AddIngridientLibrary()
        {
            var allIngridients = new List<Ingridient>();
            //var spices = new IngridientsToDBData().SpicesAndHerbs;
            //var meats = new IngridientsToDBData().Meats;
            //var vegetables = new IngridientsToDBData().Vegetables;
            //var fruits = new IngridientsToDBData().Fruits;
            //var seafood = new IngridientsToDBData().FishAndSeafood;
            var ingridientsData = new IngridientsToDBData().Data;

            allIngridients.AddRange(ingridientsData.Select(i => new Ingridient { Name = i }));
            //allIngridients.AddRange(meats.Select(m => new Ingridient { Name = m }));
            //allIngridients.AddRange(vegetables.Select(v => new Ingridient { Name = v }));
            //allIngridients.AddRange(fruits.Select(f => new Ingridient { Name = f }));
            //allIngridients.AddRange(seafood.Select(s => new Ingridient { Name = s }));
            _context.Ingridients.AddRange(allIngridients);
            await _context.SaveChangesAsync();

            return allIngridients;
        }
    }
}
