namespace backend.Models
{
    public class Assembler
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? UserId { get; set; } // Ссылка на аккаунт
        public User? User { get; set; }
    }
}