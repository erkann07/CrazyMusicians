using CrazyMusicians.Api.Models;
using System.Collections.Concurrent;

namespace CrazyMusicians.Api.Data
{
    public class InMemoryMusicianRepository : IMusicianRepository
    {
        private readonly ConcurrentDictionary<int, Musician> _store = new();
        private int _nextId = 1;

        public InMemoryMusicianRepository()
        {
            // Seed using your table entries (10 rows)
            Add(new Musician { Name = "Ahmet Çalgı", Profession = "Ünlü Çalgı Çalar", FunFact = "Her zaman yanlış nota çalar, ama çok eğlenceli", CrazinessLevel = 7 });
            Add(new Musician { Name = "Zeynep Melodi", Profession = "Popüler Melodi Yazarı", FunFact = "Şarkıları yanlış anlaşılır ama çok popüler", CrazinessLevel = 6 });
            Add(new Musician { Name = "Cemil Akor", Profession = "Çılgın Akorist", FunFact = "Akorları sık değiştirir, ama şaşırtıcı derecede yetenekli", CrazinessLevel = 8 });
            Add(new Musician { Name = "Fatma Nota", Profession = "Sürpriz Nota Üreticisi", FunFact = "Nota üretirken sürekli sürprizler hazırlar", CrazinessLevel = 9 });
            Add(new Musician { Name = "Hasan Ritim", Profession = "Ritim Canavarı", FunFact = "Her ritmi kendi tarzında yapar, hiç uymaz ama komiktir", CrazinessLevel = 7 });
            Add(new Musician { Name = "Elif Armoni", Profession = "Armoni Ustası", FunFact = "Armonilerini bazen yanlış çalar, ama çok yaratıcıdır", CrazinessLevel = 6 });
            Add(new Musician { Name = "Ali Perde", Profession = "Perde Uygulayıcı", FunFact = "Her perdeyi farklı şekilde çalar, her zaman sürprizlidir", CrazinessLevel = 5 });
            Add(new Musician { Name = "Ayşe Rezonans", Profession = "Rezonans Uzmanı", FunFact = "Rezonans konusunda uzman, ama bazen çok gürültü çıkarır", CrazinessLevel = 6 });
            Add(new Musician { Name = "Murat Ton", Profession = "Tonlama Meraklısı", FunFact = "Tonlamalarındaki farklılıklar bazen komik, ama oldukça ilginç", CrazinessLevel = 6 });
            Add(new Musician { Name = "Selin Akor", Profession = "Akor Sihirbazı", FunFact = "Akorları değiştirdiğinde bazen sihirli bir hava yaratır", CrazinessLevel = 9 });
        }

        public IEnumerable<Musician> GetAll() => _store.Values.OrderBy(m => m.Id);

        public Musician? GetById(int id) => _store.TryGetValue(id, out var m) ? m : null;

        // simple search: q searches Name, Profession or FunFact; pagination optional
        public IEnumerable<Musician> Search(string? q, int? minCraziness, int? page, int? pageSize)
        {
            var query = _store.Values.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(m =>
                    m.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    m.Profession.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    m.FunFact.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            if (minCraziness.HasValue)
                query = query.Where(m => m.CrazinessLevel >= minCraziness.Value);

            if (page.HasValue && pageSize.HasValue && page > 0 && pageSize > 0)
                query = query.Skip((page.Value - 1) * pageSize.Value).Take(pageSize.Value);

            return query.OrderBy(m => m.Id).ToList();
        }

        public Musician Add(Musician musician)
        {
            musician.Id = _nextId++;
            _store[musician.Id] = musician;
            return musician;
        }

        public bool Update(Musician musician)
        {
            if (!_store.ContainsKey(musician.Id)) return false;
            _store[musician.Id] = musician;
            return true;
        }

        public bool Delete(int id) => _store.TryRemove(id, out _);

        public bool Exists(int id) => _store.ContainsKey(id);
    }
}
