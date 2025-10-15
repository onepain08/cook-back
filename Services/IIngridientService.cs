using cook_back.DTOs.IngridientDTOs;
using cook_back.Models;

namespace cook_back.Services
{
    public interface IIngridientService
    {
        Task<IEnumerable<IngridientResponse>> GetAll();
        Task<IngridientResponse?> Add(IngridientRequest ingridientRequest);
        Task<List<Ingridient>> AddIngridientLibrary();
        Task<IngridientResponse?> Edit(IngridientEditDTO ingridientRequest);
    }
}
