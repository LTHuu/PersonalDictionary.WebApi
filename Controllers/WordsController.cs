using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalDictionary.WebApi.DTO; // Đảm bảo đúng namespace của folder DTO
using PersonalDictionary.WebApi.Models;

namespace PersonalDictionary.WebApi.Controllers // Phải nằm trong một Namespace
{
    [ApiController]
    [Route("api/[controller]")]
    public class WordsController : ControllerBase
    {
        private readonly DictionaryDbContext _context;

        public WordsController(DictionaryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<WordResponseDTO>>> GetAllWord()
        {
            var words = await _context.Words
                .Select(w => new WordResponseDTO
                {
                    Id = w.Id,
                    Text = w.Text,
                    Pronunciation = w.Pronunciation,
                    Meanings = w.Meanings.Select(m => $"{m.PartOfSpeech}: {m.VietnameseMeaning} (Example: {m.ExampleEnglish} - {m.ExampleVietnamese})").ToList()
                })
                .ToListAsync();

            return Ok(words);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWord(int id)
        {
            var word = await _context.Words.FindAsync(id);
            if (word == null)
            {
                return NotFound();
            }
            _context.Words.Remove(word);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{Wordid}")]
        public async Task<IActionResult> UpdateWord(int Wordid, UpdateWordDTO updateWordDto)
        {
            var word = await _context.Words.Include(w => w.Meanings).FirstOrDefaultAsync(w => w.Id == Wordid);
            if (word == null)
            {
                return NotFound();
            }
            // Cập nhật thông tin từ DTO
            word.Text = updateWordDto.Text;
            word.Pronunciation = updateWordDto.Pronunciation;

            await _context.SaveChangesAsync();
            return NoContent();
        }



        [HttpPost]
        public async Task<ActionResult<WordResponseDTO>> PostWord(CreateWordDto createWordDto)
        {
            // 1. Kiểm tra xem từ đã tồn tại chưa
            var isExist = await _context.Words
                .AnyAsync(w => w.Text.ToLower() == createWordDto.Text.ToLower());

            if (isExist)
            {
                return BadRequest("Từ này đã tồn tại trong từ điển.");
            }

            // 2. Chuyển từ DTO sang Model (Entity)
            var wordEntity = new Word
            {
                Text = createWordDto.Text,
                Pronunciation = createWordDto.Pronunciation,
                CreatedAt = DateTime.UtcNow,
                Meanings = createWordDto.Meanings.Select(m => new Meaning
                {
                    PartOfSpeech = m.PartOfSpeech,
                    VietnameseMeaning = m.VietnameseMeaning,
                    ExampleEnglish = m.ExampleEnglish,
                    ExampleVietnamese = m.ExampleVietnamese
                }).ToList()
            };

            // 3. Lưu vào DB
            _context.Words.Add(wordEntity);
            await _context.SaveChangesAsync();

            // 4. Chuyển ngược lại DTO để trả về cho Client
            var responseDto = new WordResponseDTO
            {
                Id = wordEntity.Id,
                Text = wordEntity.Text,
                Pronunciation = wordEntity.Pronunciation,
                Meanings = wordEntity.Meanings.Select(m => $"{m.PartOfSpeech}: {m.VietnameseMeaning} (Example: {m.ExampleEnglish} - {m.ExampleVietnamese})").ToList()
            };

            return CreatedAtAction(nameof(GetWordById), new { id = wordEntity.Id }, responseDto);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WordResponseDTO>>> GetWords()
        {
            // Lấy danh sách từ DB và chuyển sang DTO ngay trong truy vấn
            var words = await _context.Words
                .Select(w => new WordResponseDTO
                {
                    Id = w.Id,
                    Text = w.Text,
                    Pronunciation = w.Pronunciation,
                    Meanings = w.Meanings.Select(m => $"{m.PartOfSpeech}: {m.VietnameseMeaning} (Example: {m.ExampleEnglish} - {m.ExampleVietnamese})").ToList()
                })
                .ToListAsync();

            return Ok(words);
        }

        // Hàm phụ trợ để CreatedAtAction hoạt động
        [HttpGet("{id}")]
        public async Task<ActionResult<WordResponseDTO>> GetWordById(int id)
        {
            var word = await _context.Words.FindAsync(id);
            if (word == null) return NotFound();

            return Ok(new WordResponseDTO { Id = word.Id, Text = word.Text, Pronunciation = word.Pronunciation });
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<WordResponseDTO>>> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Ok(new List<WordResponseDTO>());
            }

            var q = query.Trim().ToLower();

            var words = await _context.Words
                .Where(w => (w.Text ?? string.Empty).ToLower().Contains(q)
                            || (w.Pronunciation ?? string.Empty).ToLower().Contains(q)
                            || w.Meanings.Any(m => (m.PartOfSpeech ?? string.Empty).ToLower().Contains(q)
                                                 || (m.VietnameseMeaning ?? string.Empty).ToLower().Contains(q)
                                                 || (m.ExampleEnglish ?? string.Empty).ToLower().Contains(q)
                                                 || (m.ExampleVietnamese ?? string.Empty).ToLower().Contains(q)))
                .Select(w => new WordResponseDTO
                {
                    Id = w.Id,
                    Text = w.Text,
                    Pronunciation = w.Pronunciation,
                    Meanings = w.Meanings.Select(m => $"{m.PartOfSpeech}: {m.VietnameseMeaning} (Example: {m.ExampleEnglish} - {m.ExampleVietnamese})").ToList()
                })
                .ToListAsync();

            return Ok(words);
        }
    }
}