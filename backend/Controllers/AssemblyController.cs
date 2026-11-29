using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using backend.Data;
using backend.Dtos;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/assembly")]
    public class AssemblyController : ControllerBase
    {
        private readonly AppDbContext _context;

        private const int StatusNew = 1;
        private const int StatusInProgress = 2;
        private const int StatusClosed = 3;
        private const int StatusCancelled = 4;

        public AssemblyController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetList()
        {
            var items = await _context.Assemblies
                .AsNoTracking()
                .Include(a => a.EquipmentModel)
                .Include(a => a.CustomerNavigation)
                .Include(a => a.StatusNavigation)
                .Include(a => a.Assignee)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new AssemblyListItemResponse
                {
                    Id = a.Id,
                    Number = a.Number,
                    EquipmentName = a.EquipmentModel != null ? a.EquipmentModel.Name : "Не указано",
                    CustomerName = a.CustomerNavigation != null ? a.CustomerNavigation.Name : "Не указано",
                    StatusCode = a.StatusNavigation != null ? a.StatusNavigation.Name : "Нет",
                    // Мапим английский код статуса в русское название для фронта
                    StatusNameRu = a.StatusNavigation != null 
                        ? (a.StatusNavigation.Name == "New" ? "Не начато" :
                           a.StatusNavigation.Name == "InProgress" ? "Сборка" :
                           a.StatusNavigation.Name == "Closed" ? "Отгружено" :
                           a.StatusNavigation.Name == "Cancelled" ? "Переделка/доработка" : a.StatusNavigation.Name)
                        : "Нет",
                    CreatedAt = a.CreatedAt,
                    AssigneeName = a.Assignee != null ? a.Assignee.Name : null
                })
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Assemblies.FindAsync(id);
            if (item == null) 
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");
            
            return Ok(ToResponse(item));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAssemblyRequest request)
        {
            // ModelState проверяется автоматически благодаря [ApiController]
            
            if (!await _context.EquipmentModels.AnyAsync(e => e.Id == request.EquipmentName))
                return Problem(statusCode: 400, title: $"Оборудование с id={request.EquipmentName} не найдено");
            
            if (!await _context.Customers.AnyAsync(c => c.Id == request.Customer))
                return Problem(statusCode: 400, title: $"Заказчик с id={request.Customer} не найден");
            
            if (request.Electrician.HasValue &&
                !await _context.Electricians.AnyAsync(e => e.Id == request.Electrician.Value))
                return Problem(statusCode: 400, title: $"Электрик с id={request.Electrician} не найден");

            var maxNumber = await _context.Assemblies.MaxAsync(a => (int?)a.Number) ?? 100; // Начинаем с 101, если пусто

            var item = new Assembly
            {
                Number = maxNumber + 1,
                EquipmentName = request.EquipmentName,
                Customer = request.Customer,
                Status = StatusNew, // 1 = New
                OrderDate = request.OrderDate ?? DateTime.UtcNow,
                PlannedStart = request.PlannedStart,
                PlannedShipment = request.PlannedShipment,
                Electrician = request.Electrician,
                SerialNumber = request.SerialNumber,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Assemblies.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, ToResponse(item));
        }

        [HttpPatch("{id:int}/assignee")]
        public async Task<IActionResult> UpdateAssignee(int id, [FromBody] UpdateAssigneeRequest request)
        {
            var item = await _context.Assemblies.FindAsync(id);
            if (item == null) 
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");

            if (!await _context.Users.AnyAsync(u => u.Id == request.AssigneeUserId))
                return Problem(statusCode: 400, title: $"Пользователь с id={request.AssigneeUserId} не найден");

            item.AssigneeUserId = request.AssigneeUserId;
            await _context.SaveChangesAsync();

            return Ok(ToResponse(item));
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            var item = await _context.Assemblies.FindAsync(id);
            if (item == null) 
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");

            var statusExists = await _context.Statuses.AnyAsync(s => s.Id == request.Status);
            if (!statusExists)
                return Problem(statusCode: 400, title: $"Статус с id={request.Status} не существует в справочнике");

            var current = item.Status ?? StatusNew;

            if (current == StatusClosed || current == StatusCancelled)
                return Problem(statusCode: 409, title: "Заявка в терминальном статусе, изменение запрещено");

            if (request.Status == StatusInProgress && item.AssigneeUserId == null)
                return Problem(statusCode: 409, title: "Нельзя перевести в InProgress без назначенного исполнителя");

            if (request.Status == StatusClosed && current != StatusInProgress)
                return Problem(statusCode: 409, title: "В Closed можно перевести только из InProgress");

            if (request.Status == current)
                return Problem(statusCode: 409, title: $"Заявка уже находится в статусе {current}");

            item.Status = request.Status;
            await _context.SaveChangesAsync();

            return Ok(ToResponse(item));
        }

        private static AssemblyResponse ToResponse(Assembly a) => new()
        {
            Id = a.Id,
            Number = a.Number,
            EquipmentName = a.EquipmentName,
            OrderDate = a.OrderDate,
            Customer = a.Customer,
            Status = a.Status,
            PlannedStart = a.PlannedStart,
            ActualStart = a.ActualStart,
            ActualEnd = a.ActualEnd,
            PlannedShipment = a.PlannedShipment,
            ActualShipment = a.ActualShipment,
            Electrician = a.Electrician,
            SerialNumber = a.SerialNumber,
            Notes = a.Notes,
            PackagingInfo = a.PackagingInfo,
            DisassemblyInfo = a.DisassemblyInfo,
            CreatedAt = a.CreatedAt,
            CreatedByUserId = a.CreatedByUserId,
            AssigneeUserId = a.AssigneeUserId
        };
    }
}