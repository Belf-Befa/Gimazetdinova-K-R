using System.ComponentModel.DataAnnotations;

namespace backend.Dtos
{
    public class CreateAssemblyRequest
    {
        [Required(ErrorMessage = "equipmentName обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "equipmentName должен быть > 0")]
        public int EquipmentName { get; set; }

        [Required(ErrorMessage = "customer обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "customer должен быть > 0")]
        public int Customer { get; set; }

        public DateTime? OrderDate { get; set; }
        public DateTime? PlannedStart { get; set; }
        public DateTime? PlannedShipment { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "electrician должен быть > 0, если указан")]
        public int? Electrician { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "assemblerId должен быть > 0, если указан")]
        public int? AssemblerId { get; set; } // <--- ДОБАВИЛИ

        public int? SerialNumber { get; set; }

        [MaxLength(2000, ErrorMessage = "notes: не более 2000 символов")]
        public string? Notes { get; set; }
    }
}