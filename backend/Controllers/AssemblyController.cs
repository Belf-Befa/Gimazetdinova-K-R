using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using backend.Dtos;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/assembly")]
    [Authorize]
    public class AssemblyController : ControllerBase
    {
        private readonly IAssemblyService _service;

        public AssemblyController(IAssemblyService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Editor,Reader")]
        public async Task<IActionResult> GetList()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Editor,Reader")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateAssemblyRequest request)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _service.CreateAsync(request, userId);
            return result.IsSuccess 
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value) 
                : ToProblem(result);
        }

        [HttpPatch("{id:int}/assembler")]
        [Authorize(Roles = "Admin,Editor")]
        public async Task<IActionResult> UpdateAssembler(int id, [FromBody] UpdateAssemblerRequest request)
        {
            var result = await _service.UpdateAssemblerAsync(id, request);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result);
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin,Editor,Reader")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            string role = User.FindFirstValue(ClaimTypes.Role)!;
            
            var result = await _service.UpdateStatusAsync(id, request, userId, role);
            return result.IsSuccess ? Ok(result.Value) : ToProblem(result);
        }

        // Вспомогательный метод для перевода ошибок сервиса в HTTP-ответы
        private IActionResult ToProblem<T>(ServiceResult<T> result)
        {
            return result.Error switch
            {
                ServiceError.NotFound => Problem(statusCode: 404, title: result.Message),
                ServiceError.Forbidden => Problem(statusCode: 403, title: result.Message),
                ServiceError.Conflict => Problem(statusCode: 409, title: result.Message),
                ServiceError.Validation => Problem(statusCode: 400, title: result.Message),
                _ => Problem(statusCode: 500, title: "Внутренняя ошибка сервера")
            };
        }
    }
}
