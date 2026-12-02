using backend.Dtos;

namespace backend.Services
{
    public interface IAssemblyService
    {
        Task<List<AssemblyListItemResponse>> GetAllAsync();
        Task<ServiceResult<AssemblyResponse>> GetByIdAsync(int id);
        Task<ServiceResult<AssemblyResponse>> CreateAsync(CreateAssemblyRequest request, int currentUserId);
        Task<ServiceResult<AssemblyResponse>> UpdateAssemblerAsync(int id, UpdateAssemblerRequest request);
        Task<ServiceResult<AssemblyResponse>> UpdateStatusAsync(int id, UpdateStatusRequest request, int currentUserId, string currentUserRole);
    }
}