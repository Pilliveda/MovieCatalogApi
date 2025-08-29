using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MovieCatalogApi.Models
{
    public class Director
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Director name is required")]
        public string Name { get; set; }

        // Navigation property - one director can have multiple movies
        public List<Movie>? Movies { get; set; }
    }
}
