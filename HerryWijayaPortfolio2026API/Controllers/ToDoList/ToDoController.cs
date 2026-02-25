using HerryWijayaPortfolio2026API.Data;
using HerryWijayaPortfolio2026API.Models.ToDoList;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HerryWijayaPortfolio2026API.Controllers.ToDoList
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ToDoController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var todos = await _context.ToDo.ToListAsync(); // async
            return Ok(todos); // returns 200 + JSON
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "CALL ToDoList_deletetodo(@p0)",
                    id
                );

                return NoContent(); // 204 is standard for DELETE
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoDto dto)
        {
            try
            {
                var expirationUtc = dto.ExpirationDate?.ToUniversalTime();

                await _context.Database.ExecuteSqlRawAsync(
                    "CALL ToDoList_updatetodo(@p0, @p1, @p2, @p3)",
                    id,
                    dto.Name,
                    dto.IsCompleted,
                  expirationUtc  
                );

                return Ok(new { message = "Task updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateToDoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var expirationUtc = dto.ExpirationDate?.ToUniversalTime();

                await _context.Database.ExecuteSqlRawAsync(
                    "CALL ToDoList_inserttodo(@p0, @p1)",
                    dto.Name,
                    expirationUtc  
                );

                return Created("", new
                {
                    message = "Task created successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred",
                    error = ex.Message
                });
            }
        }
    }
}
