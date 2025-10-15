using cook_back.DTOs.IngridientDTOs;

namespace cook_back.DTOs.RecipieDTOs
{
    public class RecipieResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public int AuthorId { get; set; }
        public string AuthorName { get; set; }

        public List<IngridientResponse> Ingridients { get; set; }
    }
}
