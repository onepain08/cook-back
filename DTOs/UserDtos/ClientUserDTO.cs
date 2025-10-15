using cook_back.Models;

namespace cook_back.DTOs.UserDtos
{
    public class ClientUserDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<Recipie> Recipies { get; set; } = new List<Recipie>();
    }
}
