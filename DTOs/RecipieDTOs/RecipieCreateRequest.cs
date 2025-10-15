namespace cook_back.DTOs.RecipieDTOs
{
    public class RecipieCreateRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> IngridientNames { get; set; }
    }
}
