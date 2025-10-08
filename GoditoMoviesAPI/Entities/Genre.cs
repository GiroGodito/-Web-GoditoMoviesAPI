using System.ComponentModel.DataAnnotations;
using GoditoMoviesAPI.Validations;
namespace GoditoMoviesAPI.Entities
{
    public class Genre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "You must fill the name field.")]
        [StringLength(maximumLength:40)]
        [FirstLetterUppercase]
        public string Name { get; set; } = null!; //cannot be null
    }
}
