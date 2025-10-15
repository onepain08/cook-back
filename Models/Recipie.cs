using System.ComponentModel.DataAnnotations;

namespace cook_back.Models
{
    public class Recipie
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }

        public int AuthorId { get; set; }
        public User Author { get; set; }

        public ICollection<Ingridient> Ingridients { get; set; }

        public Recipie() { }
        public Recipie(string title, string description, int authorId, ICollection<Ingridient> ingridients)
        {

            Title = title;
            Description = description;
            AuthorId = authorId;
            Ingridients = ingridients;
        }
    }
}
