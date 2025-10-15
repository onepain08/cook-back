using cook_back.DTOs.RecipieDTOs;
using cook_back.Models;

namespace cook_back.Services
{
    public interface IRecipieService
    {
        Task<IEnumerable<RecipieResponse>> GetAll();
        Task<RecipieResponse> GetById(int id);
        Task<Recipie> Create(RecipieCreateRequest recipie, int callingUser);
        Task<bool?> Delete(int id);
    }
}
