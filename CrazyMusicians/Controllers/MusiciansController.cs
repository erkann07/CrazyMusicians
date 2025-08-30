using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using CrazyMusicians.Api.Data;
using CrazyMusicians.Api.Models;
using CrazyMusicians.Api.Dtos;

namespace CrazyMusicians.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class MusiciansController : ControllerBase
    {
        private readonly IMusicianRepository _repo;
        public MusiciansController(IMusicianRepository repo) => _repo = repo;

        
        [HttpGet]
        public ActionResult<IEnumerable<MusicianReadDto>> GetAll()
        {
            var items = _repo.GetAll().Select(MapToReadDto);
            return Ok(items);
        }

        
        [HttpGet("{id:int}")]
        public ActionResult<MusicianReadDto> GetById([FromRoute] int id)
        {
            var m = _repo.GetById(id);
            if (m is null) return NotFound();
            return Ok(MapToReadDto(m));
        }

      
        [HttpGet("search")]
        public ActionResult<IEnumerable<MusicianReadDto>> Search(
            [FromQuery] string? q,
            [FromQuery] int? minCraziness,
            [FromQuery] int? page,
            [FromQuery] int? pageSize)
        {
            var results = _repo.Search(q, minCraziness, page, pageSize).Select(MapToReadDto);
            return Ok(results);
        }

        
        [HttpPost]
        public ActionResult<MusicianReadDto> Create([FromBody] MusicianCreateDto dto)
        {
           
            var entity = new Musician
            {
                Name = dto.Name,
                Profession = dto.Profession,
                FunFact = dto.FunFact,
                CrazinessLevel = dto.CrazinessLevel
            };
            var created = _repo.Add(entity);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToReadDto(created));
        }

        
        [HttpPut("{id:int}")]
        public ActionResult Update([FromRoute] int id, [FromBody] MusicianUpdateDto dto)
        {
            var existing = _repo.GetById(id);
            if (existing is null) return NotFound();

            existing.Name = dto.Name;
            existing.Profession = dto.Profession;
            existing.FunFact = dto.FunFact;
            existing.CrazinessLevel = dto.CrazinessLevel;

            _repo.Update(existing);
            return NoContent();
        }

       
        [HttpPatch("{id:int}")]
        public ActionResult PartialUpdate([FromRoute] int id, [FromBody] JsonPatchDocument<MusicianPatchDto> patchDoc)
        {
            var existing = _repo.GetById(id);
            if (existing is null) return NotFound();

            var patchDto = new MusicianPatchDto
            {
                Name = existing.Name,
                Profession = existing.Profession,
                FunFact = existing.FunFact,
                CrazinessLevel = existing.CrazinessLevel
            };

            patchDoc.ApplyTo(patchDto, (Microsoft.AspNetCore.JsonPatch.Adapters.IObjectAdapter)ModelState);
            if (!TryValidateModel(patchDto))
                return ValidationProblem(ModelState);

            if (patchDto.Name is not null) existing.Name = patchDto.Name;
            if (patchDto.Profession is not null) existing.Profession = patchDto.Profession;
            if (patchDto.FunFact is not null) existing.FunFact = patchDto.FunFact;
            if (patchDto.CrazinessLevel.HasValue) existing.CrazinessLevel = patchDto.CrazinessLevel.Value;

            _repo.Update(existing);
            return NoContent();
        }

       
        [HttpDelete("{id:int}")]
        public ActionResult Delete([FromRoute] int id)
        {
            if (!_repo.Exists(id)) return NotFound();
            _repo.Delete(id);
            return NoContent();
        }

        private static MusicianReadDto MapToReadDto(Musician m) => new()
        {
            Id = m.Id,
            Name = m.Name,
            Profession = m.Profession,
            FunFact = m.FunFact,
            CrazinessLevel = m.CrazinessLevel
        };
    }
}
