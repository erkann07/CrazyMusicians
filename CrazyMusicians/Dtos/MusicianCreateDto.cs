using System.ComponentModel.DataAnnotations;

namespace CrazyMusicians.Api.Dtos
{
    public class MusicianCreateDto
    {
        [Required, StringLength(60)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Profession { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string FunFact { get; set; } = string.Empty;

        [Range(1, 10)]
        public int CrazinessLevel { get; set; } = 5;
    }
}
