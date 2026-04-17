using AspNetHwUnitTests.Models;
using AspNetHwUnitTests.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AspNetHwUnitTests.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryController(IBookRepository bookRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetAllAsync()
        {
            return Ok(await bookRepository.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetByIdAsync(int id)
        {
            Book? book = await bookRepository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult> AddAsync([FromBody] Book book)
        {
            if(string.IsNullOrWhiteSpace(book.Title))
            {
                return BadRequest("Title cannot be empty");
            }
            await bookRepository.AddAsync(book);
            return CreatedAtAction(nameof(GetByIdAsync), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] Book book)
        {
            if(id != book.Id)
            {
                return BadRequest("Id in URL and body must match");
            }

            bool result = await bookRepository.UpdateAsync(book);

            if (result)
                return NoContent();
            else
                return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            bool result = await bookRepository.DeleteByIdAsync(id);
            if (result)
                return NoContent();
            else
                return NotFound();
        }
    }
}
