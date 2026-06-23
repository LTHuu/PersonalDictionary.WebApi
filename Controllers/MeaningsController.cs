using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalDictionary.WebApi.DTO;
using PersonalDictionary.WebApi.Models;

namespace PersonalDictionary.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeaningsController : ControllerBase
    {
        private readonly DictionaryDbContext _context;

        public MeaningsController(DictionaryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MeaningResponseDTO>>> GetAll()
        {
            var meanings = await _context.Meanings
                .Include(m => m.Word)
                .Select(m => new MeaningResponseDTO
                {
                    Id = m.Id,
                    WordId = m.WordId,
                    WordText = m.Word != null ? m.Word.Text : string.Empty,
                    PartOfSpeech = m.PartOfSpeech,
                    VietnameseMeaning = m.VietnameseMeaning,
                    ExampleEnglish = m.ExampleEnglish,
                    ExampleVietnamese = m.ExampleVietnamese
                })
                .ToListAsync();

            return Ok(meanings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MeaningResponseDTO>> GetById(int id)
        {
            var m = await _context.Meanings.Include(x => x.Word).FirstOrDefaultAsync(x => x.Id == id);
            if (m == null) return NotFound();

            var dto = new MeaningResponseDTO
            {
                Id = m.Id,
                WordId = m.WordId,
                WordText = m.Word != null ? m.Word.Text : string.Empty,
                PartOfSpeech = m.PartOfSpeech,
                VietnameseMeaning = m.VietnameseMeaning,
                ExampleEnglish = m.ExampleEnglish,
                ExampleVietnamese = m.ExampleVietnamese
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<MeaningResponseDTO>> CreateMeaning(UpdateMeaningDTO createDto)
        {
            // Ensure parent word exists
            var word = await _context.Words.FindAsync(createDto.WordId);
            if (word == null) return BadRequest("Word not found.");

            var meaning = new Meaning
            {
                WordId = createDto.WordId,
                PartOfSpeech = createDto.PartOfSpeech,
                VietnameseMeaning = createDto.VietnameseMeaning,
                ExampleEnglish = createDto.ExampleEnglish ?? string.Empty,
                ExampleVietnamese = createDto.ExampleVietnamese ?? string.Empty
            };

            _context.Meanings.Add(meaning);
            await _context.SaveChangesAsync();

            var dto = new MeaningResponseDTO
            {
                Id = meaning.Id,
                WordId = meaning.WordId,
                WordText = word.Text,
                PartOfSpeech = meaning.PartOfSpeech,
                VietnameseMeaning = meaning.VietnameseMeaning,
                ExampleEnglish = meaning.ExampleEnglish,
                ExampleVietnamese = meaning.ExampleVietnamese
            };

            return CreatedAtAction(nameof(GetById), new { id = meaning.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMeaning(int id, UpdateMeaningDTO updateMeaningDto)
        {
            var meaning = await _context.Meanings.FindAsync(id);
            if (meaning == null) return NotFound();

            // Optionally validate WordId
            if (meaning.WordId != updateMeaningDto.WordId)
            {
                var w = await _context.Words.FindAsync(updateMeaningDto.WordId);
                if (w == null) return BadRequest("Target WordId does not exist.");
                meaning.WordId = updateMeaningDto.WordId;
            }

            meaning.PartOfSpeech = updateMeaningDto.PartOfSpeech;
            meaning.VietnameseMeaning = updateMeaningDto.VietnameseMeaning;
            meaning.ExampleEnglish = updateMeaningDto.ExampleEnglish ?? string.Empty;
            meaning.ExampleVietnamese = updateMeaningDto.ExampleVietnamese ?? string.Empty;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMeaning(int id)
        {
            var meaning = await _context.Meanings.FindAsync(id);
            if (meaning == null) return NotFound();
            _context.Meanings.Remove(meaning);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
