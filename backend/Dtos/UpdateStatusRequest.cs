using System.ComponentModel.DataAnnotations;

namespace backend.Dtos
{
    public class UpdateStatusRequest
    {
        [Range(1, 4, ErrorMessage = "status: допустимы значения 1 (New), 2 (InProgress), 3 (Closed), 4 (Cancelled)")]
        public int Status { get; set; }
    }
}