using flash_card_api.Datas;
using flash_card_api.Dtos;
using flash_card_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace flash_card_api.Controllers
{
    [ApiController]
    [Route("api/vocabularies")]
    public class VocabulariesController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public VocabulariesController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<List<VocabularyResponse>>> GetAll()
        {
            var words = await _dbContext.Vocabularies
                .OrderBy(v => v.Id)
                .Select(v => new VocabularyResponse
                {
                    Id = v.Id,
                    Word = v.Word,
                    Meaning = v.Meaning,
                })
                .ToListAsync();

            return Ok(words);
        }

        [HttpPost]
        public async Task<ActionResult<VocabularyResponse>> AddNewWord(
            [FromBody] CreateVocabularyRequest request)
        {
            var word = new Vocabulary
            {
                Word = request.Word,
                Meaning = request.Meaning,
                CreatedAt = DateTime.UtcNow
            };


            await _dbContext.AddAsync(word);
            await _dbContext.SaveChangesAsync();

            var response = new VocabularyResponse
            {
                Id = word.Id,
                Word = word.Word,
                Meaning = word.Meaning,
            };

            return CreatedAtAction(
                nameof(GetById),
                new {id = word.Id},
                response);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<VocabularyResponse>> GetById(long id)
        {
            var word = await _dbContext.Vocabularies.FindAsync(id);

            if(word == null)
            {
                return NotFound();
            }

            return Ok(new VocabularyResponse
            {
                Id = word.Id,
                Word = word.Word,
                Meaning = word.Meaning,
            });
        }

        [HttpPatch("{id:long}")]
        public async Task<ActionResult<VocabularyResponse>> UpdateWordsById(long id, [FromBody] CreateVocabularyRequest updateRequest)
        {
            var word = await _dbContext.Vocabularies.FindAsync(id);
            if(word == null)
                return NotFound();

            word.Word = String.IsNullOrEmpty(updateRequest.Word) ? word.Word : updateRequest.Word;
            word.Meaning = String.IsNullOrEmpty(updateRequest.Meaning) ? word.Meaning : updateRequest.Meaning;
            _dbContext.Update(word);
            await _dbContext.SaveChangesAsync();

            var response = new VocabularyResponse
            {
                Id = word.Id,
                Word = word.Word,
                Meaning = word.Meaning,
            };

            return Ok(response);
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult> DeleteWord(long id)
        {
            var word = await _dbContext.Vocabularies.FindAsync(id);
            if (word == null)
                return NotFound();

            _dbContext.Remove(word);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }
    }
}
