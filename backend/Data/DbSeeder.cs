using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public static class DbSeeder
    {
        public static async Task SeedPasswordsAsync(AppDbContext context)
        {
            // Ищем пользователей с учебным паролем "hash"
            var users = await context.Users.Where(u => u.PasswordHash == "hash").ToListAsync();

            if (users.Any())
            {
                foreach (var user in users)
                {
                    // Генерируем настоящий BCrypt-хэш для пароля "Passw0rd!"
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Passw0rd!");
                }
                await context.SaveChangesAsync();
            }
        }
    }
}