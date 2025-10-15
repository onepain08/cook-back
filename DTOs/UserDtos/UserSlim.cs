using cook_back.Models;

namespace cook_back.DTOs.UserDtos
{
    public class UserSlim
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = "User";
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryDate { get; set; }
        public ICollection<Recipie> Recipies { get; set; } = new List<Recipie>();
    }
}
