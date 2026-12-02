using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using backend.Dtos;

namespace backend.Services
{
    public class AssemblyService : IAssemblyService
    {
        private readonly AppDbContext _context;

        private const int StatusNew = 1;
        private const int StatusInProgress = 2;
        private const int StatusClosed = 3;
        private const int StatusCancelled = 4;

        public AssemblyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AssemblyListItemResponse>> GetAllAsync()
        {
            return await _context.Assemblies
                .AsNoTracking()
                .Include(a => a.EquipmentModel)
                .Include(a => a.CustomerNavigation)
                .Include(a => a.StatusNavigation)
                .Include(a => a.AssemblerNavigation)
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
        }

        public async Task<ServiceResult<AssemblyResponse>> GetByIdAsync(int id)
        {
            var item = await _context.Assemblies.FindAsync(id);
            if (item == null) return ServiceResult<AssemblyResponse>.NotFound($"Заявка с id={id} не найдена");
            return ServiceResult<AssemblyResponse>.Ok(ToResponse(item));
        }

        public async Task<ServiceResult<AssemblyResponse>> CreateAsync(CreateAssemblyRequest request, int currentUserId)
        {
            if (!await _context.EquipmentModels.AnyAsync(e => e.Id == request.EquipmentId))
                return ServiceResult<AssemblyResponse>.Invalid($"Оборудование с id={request.EquipmentId} не найдено");
            
            if (!await _context.Customers.AnyAsync(c => c.Id == request.Customer))
                return ServiceResult<AssemblyResponse>.Invalid($"Заказчик с id={request.Customer} не найден");
            
            if (request.Electrician.HasValue && !await _context.Electricians.AnyAsync(e => e.Id == request.Electrician.Value))
                return ServiceResult<AssemblyResponse>.Invalid($"Электрик с id={request.Electrician} не найден");
            
            if (request.AssemblerId.HasValue && !await _context.Assemblers.AnyAsync(a => a.Id == request.AssemblerId.Value))
                return ServiceResult<AssemblyResponse>.Invalid($"Сборщик с id={request.AssemblerId} не найден");

            var maxNumber = await _context.Assemblies.MaxAsync(a => (int?)a.Number) ?? 100;

            var item = new Assembly
            {
                Number = maxNumber + 1,
                EquipmentId = request.EquipmentId,
                Customer = request.Customer,
                Status = StatusNew,
                OrderDate = request.OrderDate ?? DateTime.UtcNow,
                PlannedStart = request.PlannedStart,
                PlannedShipment = request.PlannedShipment,
                Electrician = request.Electrician,
                SerialNumber = request.SerialNumber,
                Notes = request.Notes,
                AssemblerId = request.AssemblerId,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = currentUserId
            };

            _context.Assemblies.Add(item);
            await _context.SaveChangesAsync();

            return ServiceResult<AssemblyResponse>.Ok(ToResponse(item));
        }

        public async Task<ServiceResult<AssemblyResponse>> UpdateAssemblerAsync(int id, UpdateAssemblerRequest request)
        {
            var item = await _context.Assemblies.FindAsync(id);
            if (item == null) return ServiceResult<AssemblyResponse>.NotFound($"Заявка с id={id} не найдена");

            if (!await _context.Assemblers.AnyAsync(a => a.Id == request.AssemblerId))
                return ServiceResult<AssemblyResponse>.Invalid($"Сборщик с id={request.AssemblerId} не найден");

            item.AssemblerId = request.AssemblerId;
            await _context.SaveChangesAsync();

            return ServiceResult<AssemblyResponse>.Ok(ToResponse(item));
        }

        public async Task<ServiceResult<AssemblyResponse>> UpdateStatusAsync(int id, UpdateStatusRequest request, int currentUserId, string currentUserRole)
        {
            var item = await _context.Assemblies
                .Include(a => a.AssemblerNavigation)
                .FirstOrDefaultAsync(a => a.Id == id);
            
            if (item == null) return ServiceResult<AssemblyResponse>.NotFound($"Заявка с id={id} не найдена");

            if (currentUserRole == "Reader")
            {
                if (item.AssemblerNavigation == null || item.AssemblerNavigation.UserId != currentUserId)
                    return ServiceResult<AssemblyResponse>.Forbidden("Вы не назначены сборщиком на этот заказ");
            }
            
            var statusExists = await _context.Statuses.AnyAsync(s => s.Id == request.Status);
            if (!statusExists) return ServiceResult<AssemblyResponse>.Invalid($"Статус с id={request.Status} не существует");

            var current = item.Status ?? StatusNew;

            if (current == StatusClosed || current == StatusCancelled)
                return ServiceResult<AssemblyResponse>.Conflict("Заявка в терминальном статусе");

            if (request.Status == StatusInProgress && item.AssemblerId == null)
                return ServiceResult<AssemblyResponse>.Conflict("Нельзя перевести в InProgress без сборщика");

            if (request.Status == StatusClosed && current != StatusInProgress)
                return ServiceResult<AssemblyResponse>.Conflict("В Closed можно перевести только из InProgress");

            if (request.Status == current)
                return ServiceResult<AssemblyResponse>.Conflict($"Заявка уже в статусе {current}");

            item.Status = request.Status;
            await _context.SaveChangesAsync();

            return ServiceResult<AssemblyResponse>.Ok(ToResponse(item));
        }

        private static AssemblyResponse ToResponse(Assembly a) => new()
        {
            Id = a.Id,
            Number = a.Number,
            EquipmentId = a.EquipmentId,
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