namespace backend.Dtos
{
    public class AssemblyListItemResponse
    {
        public int Id { get; set; }
        public int? Number { get; set; }
        public string? EquipmentName { get; set; }
        public string? CustomerName { get; set; }
        public string? StatusCode { get; set; }
        public string? StatusNameRu { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? AssigneeName { get; set; }
        public string? Notes { get; set; }
    }
}