using CrazyMusicians.Api.Models;

namespace CrazyMusicians.Api.Data
{
    public interface IMusicianRepository
    {
        IEnumerable<Musician> GetAll();
        Musician? GetById(int id);
        IEnumerable<Musician> Search(string? q, int? minCraziness, int? page, int? pageSize);
        Musician Add(Musician musician);
        bool Update(Musician musician);
        bool Delete(int id);
        bool Exists(int id);
    }
}
