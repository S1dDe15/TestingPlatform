using Microsoft.AspNetCore.Mvc;

namespace TestingPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // базовый маршрут: /api/students
    public class StudentsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllStudents() => Ok("Список студентов");


        [HttpGet("{id:int}")]
        public IActionResult GetStudentById(int id)
        {
            if (id <= 0)
                return BadRequest("Некорретный id");
            if (id == 1)
                return Ok("Студент 1");
            return NotFound();
        }
    }
}
