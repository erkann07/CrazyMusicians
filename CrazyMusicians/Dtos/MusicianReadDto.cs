namespace CrazyMusicians.Api.Dtos
{
    public class MusicianReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Profession { get; set; } = string.Empty;
        public string FunFact { get; set; } = string.Empty;
        public int CrazinessLevel { get; set; }
    }
}
