using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListAPI.Models;
using Utils.Data.UnitOfWorks;

namespace TodoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodosController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public TodosController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        // /api/todos
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            return Ok(unitOfWork.GetRepository<TodoItem>().Query().ToList()); // 200 Ok
        }

        // /api/todos/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TodoItem>> GetById(int id)
        {
            var repo = unitOfWork.GetRepository<TodoItem>();
            var item = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            return item != null ? Ok(item) : NotFound(); // 200 Ok veya 404 Not Found
        }

        // /api/todos
        [HttpPost]
        public async Task<ActionResult<TodoItem>> Create(CreateTodoRequest request)
        {
            var repo = unitOfWork.GetRepository<TodoItem>();
            var todo = new TodoItem { Title = request.Title };
            await repo.CreateAsync(todo);
            var result = await unitOfWork.CommitAsync();

            if (result.IsSuccess)
            {
                return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
            }
            return BadRequest(result.Errors); // 400 
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, UpdateTodoRequest request)
        {
            var repo = unitOfWork.GetRepository<TodoItem>();
            var todo = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (todo is null)
            {
                return NotFound();
            }
            if (todo.Id != request.Id)
            {
                return BadRequest();
            }

            todo.Title = request.Title;
            todo.IsCompleted = request.IsCompleted;
            repo.Update(todo);
            var result = await unitOfWork.CommitAsync();

            if (result.IsSuccess)
            {
                return NoContent();
            }

            return BadRequest(result.Errors);
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult<TodoItem>> Toggle(int id)
        {
            var repo = unitOfWork.GetRepository<TodoItem>();
            var todo = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (todo is null)
            {
                return NotFound();
            }

            todo.IsCompleted = !todo.IsCompleted;
            repo.Update(todo);
            var result = await unitOfWork.CommitAsync();

            if (result.IsSuccess)
            {
                return NoContent();
            }

            return BadRequest(result.Errors);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var repo = unitOfWork.GetRepository<TodoItem>();
            var todo = await repo.Query().FirstOrDefaultAsync(x => x.Id == id);
            if (todo is null)
            {
                return NotFound();
            }
            repo.Delete(todo);
            var result = await unitOfWork.CommitAsync();
            if (result.IsSuccess)
            {
                return NoContent();
            }

            return BadRequest(result.Errors);
        }
    }
}
