using System;
using System.Collections.Generic;

namespace backend.Models
{
    public class Assembly
    {
        public int Id { get; set; }
        public int? Number { get; set; }
        public int? EquipmentName { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? Customer { get; set; }
        public int? Status { get; set; }
        public DateTime? PlannedStart { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }
        public DateTime? PlannedShipment { get; set; }
        public DateTime? ActualShipment { get; set; }
        public int? Electrician { get; set; }
        
        public int? AssemblerId { get; set; } // <--- БЫЛО AssigneeUserId
        
        public int? SerialNumber { get; set; }
        public string? Notes { get; set; }
        public string? PackagingInfo { get; set; }
        public string? DisassemblyInfo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedByUserId { get; set; }

        // --- НАВИГАЦИОННЫЕ СВОЙСТВА ---
        public EquipmentModel? EquipmentModel { get; set; }
        public Customer? CustomerNavigation { get; set; }
        public Status? StatusNavigation { get; set; }
        public Electrician? ElectricianNavigation { get; set; }
        public User? CreatedBy { get; set; }
        
        public Assembler? AssemblerNavigation { get; set; } // <--- БЫЛО Assignee
    }
}