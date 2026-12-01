using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Models;
using backend.Data;
using backend.Dtos;
using Npgsql;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/assembly")]
    [Authorize]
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
        [Authorize(Roles = "admin,editor,reader")]
        public async Task<IActionResult> GetList()
        {
            var items = await _context.Assemblies
                .AsNoTracking()
                .Include(a => a.EquipmentModel)
                .Include(a => a.CustomerNavigation)
                .Include(a => a.StatusNavigation)
                .Include(a => a.AssemblerNavigation) // <--- ВЫВОДИМ ИМЯ СБОРЩИКА
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new AssemblyListItemResponse
                {
                    Id = a.Id,
                    Number = a.Number,
                    EquipmentName = a.EquipmentModel != null ? a.EquipmentModel.Name : "Не указано",
                    CustomerName = a.CustomerNavigation != null ? a.CustomerNavigation.Name : "Не указано",
                    StatusCode = a.StatusNavigation != null ? a.StatusNavigation.Name : "Нет",
                    StatusNameRu = a.StatusNavigation != null 
                        ? (a.StatusNavigation.Name == "New" ? "Не начато" :
                           a.StatusNavigation.Name == "InProgress" ? "Сборка" :
                           a.StatusNavigation.Name == "Closed" ? "Отгружено" :
                           a.StatusNavigation.Name == "Cancelled" ? "Переделка/доработка" : a.StatusNavigation.Name)
                        : "Нет",
                    CreatedAt = a.CreatedAt,
                    AssigneeName = a.AssemblerNavigation != null ? a.AssemblerNavigation.Name : null,
                    Notes = a.Notes
                })
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "admin,editor,reader")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Assemblies.FindAsync(id);
            if (item == null) 
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");
            
            return Ok(ToResponse(item));
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Create([FromBody] CreateAssemblyRequest request)
        {
            if (!await _context.EquipmentModels.AnyAsync(e => e.Id == request.EquipmentName))
                return Problem(statusCode: 400, title: $"Оборудование с id={request.EquipmentName} не найдено");
            
            if (!await _context.Customers.AnyAsync(c => c.Id == request.Customer))
                return Problem(statusCode: 400, title: $"Заказчик с id={request.Customer} не найден");
            
            if (request.Electrician.HasValue &&
                !await _context.Electricians.AnyAsync(e => e.Id == request.Electrician.Value))
                return Problem(statusCode: 400, title: $"Электрик с id={request.Electrician} не найден");
            
            // Проверяем, что сборщик существует (если передан)
            if (request.AssemblerId.HasValue && 
                !await _context.Assemblers.AnyAsync(a => a.Id == request.AssemblerId.Value))
                return Problem(statusCode: 400, title: $"Сборщик с id={request.AssemblerId} не найден");

            var maxNumber = await _context.Assemblies.MaxAsync(a => (int?)a.Number) ?? 100;

            var item = new Assembly
            {
                Number = maxNumber + 1,
                EquipmentName = request.EquipmentName,
                Customer = request.Customer,
                Status = StatusNew,
                OrderDate = request.OrderDate ?? DateTime.UtcNow,
                PlannedStart = request.PlannedStart,
                PlannedShipment = request.PlannedShipment,
                Electrician = request.Electrician,
                SerialNumber = request.SerialNumber,
                Notes = request.Notes,
                AssemblerId = request.AssemblerId, // <--- СОХРАНЯЕМ НАЗНАЧЕННОГО СБОРЩИКА
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!) // <--- СОХРАНЯЕМ АВТОРА
            };

            _context.Assemblies.Add(item);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505" })
            {
                return Problem(statusCode: 409, title: "Запись с таким номером уже существует");
            }

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, ToResponse(item));
        }

        [HttpPatch("{id:int}/assembler")]
        [Authorize(Roles = "admin,editor")]
        public async Task<IActionResult> UpdateAssembler(int id, [FromBody] UpdateAssemblerRequest request)
        {
            var item = await _context.Assemblies.FindAsync(id);
            if (item == null) 
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");

            if (!await _context.Assemblers.AnyAsync(a => a.Id == request.AssemblerId))
                return Problem(statusCode: 400, title: $"Сборщик с id={request.AssemblerId} не найден");

            item.AssemblerId = request.AssemblerId;
            await _context.SaveChangesAsync();

            return Ok(ToResponse(item));
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "admin,editor,reader")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            var item = await _context.Assemblies
                .Include(a => a.AssemblerNavigation)
                .FirstOrDefaultAsync(a => a.Id == id);
            
            if (item == null) 
                return Problem(statusCode: 404, title: $"Заявка с id={id} не найдена");

            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdStr, out int currentUserId);

            // ЛОГИКА ЛР11: Читатель (сборщик) может менять статус только своего заказа
            if (userRole == "reader")
            {
                if (item.AssemblerNavigation == null || item.AssemblerNavigation.UserId != currentUserId)
                {
                    return Problem(statusCode: 403, title: "Вы не назначены сборщиком на этот заказ и не можете менять его статус");
                }
            }
            
            var statusExists = await _context.Statuses.AnyAsync(s => s.Id == request.Status);
            if (!statusExists)
                return Problem(statusCode: 400, title: $"Статус с id={request.Status} не существует в справочнике");

            var current = item.Status ?? StatusNew;

            if (current == StatusClosed || current == StatusCancelled)
                return Problem(statusCode: 409, title: "Заявка в терминальном статусе, изменение запрещено");

            // Проверка на наличие сборщика перед переводом в работу
            if (request.Status == StatusInProgress && item.AssemblerId == null)
                return Problem(statusCode: 409, title: "Нельзя перевести в InProgress без назначенного сборщика");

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
            AssemblerId = a.AssemblerId
        };
    }
}