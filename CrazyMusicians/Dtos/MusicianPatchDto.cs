using System.ComponentModel.DataAnnotations;

namespace CrazyMusicians.Api.Dtos
{
    public class MusicianPatchDto
    {
        [StringLength(60)]
        public string? Name { get; set; }

        [StringLength(100)]
        public string? Profession { get; set; }

        [StringLength(250)]
        public string? FunFact { get; set; }

        [Range(1, 10)]
        public int? CrazinessLevel { get; set; }
    }
}
