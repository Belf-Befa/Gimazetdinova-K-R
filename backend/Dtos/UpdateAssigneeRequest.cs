using System.ComponentModel.DataAnnotations;

namespace backend.Dtos
{
    public class UpdateAssigneeRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "assigneeUserId должен быть > 0")]
        public int AssigneeUserId { get; set; }
    }
}