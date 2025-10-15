using System.ComponentModel.DataAnnotations;

namespace cook_back.Models
{
    public class Ingridient
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        //public decimal Quantity { get; set; }
        public ICollection<Recipie> Recipies { get; set; }

        public Ingridient()
        {
        }
        public Ingridient(string name)
        {
            Name = name;
            //Quantity = quantity;
        }
    }
}
