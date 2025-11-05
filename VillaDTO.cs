using System.ComponentModel.DataAnnotations;

namespace WebVilla.Models.Dto
{
    public  class VillaDTO
    {
        public  int Id { get; set; }
        [Required(ErrorMessage = "Name alanı boş olamaz!")]
        [MaxLength(30)]
        public string? Name { get; set; }
        public string? Details { get; set; }
        [Required]
        public double Rate { get; set; }
        public int? Sqft { get; set; }
        public int ?Occupancy { get; set; }
        public string ?ImageUrl { get; set; }
        public string? Amenity { get; set; }

    }
}
