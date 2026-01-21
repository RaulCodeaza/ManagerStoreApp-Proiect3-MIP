using Microsoft.EntityFrameworkCore;
using Shop.data.Models;

namespace Shop.data
{
    public class UserService
    {
        ShopDbContext db = new ShopDbContext();

        public async Task<bool> RegisterAsync(string username, string password, string fullname, string role)
        {
            if (await db.Users.AnyAsync(u => u.Username == username))
                return false;

            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(password, salt);

            User user = new User();
            user.Username = username;
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
            user.FullName = fullname;
            user.Role = role;
            user.IsActive = true;

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return true;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            User? user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null) return null;

            bool ok = PasswordHasher.VerifyPassword(password, user.PasswordSalt, user.PasswordHash);

            if (ok) return user;
            return null;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            using var db = new ShopDbContext();
            return await db.Users.ToListAsync();
        }

        public async Task DeleteUserAsync(int userId)
        {
            using var db = new ShopDbContext();

            var user = await db.Users.FindAsync(userId);

            if (user != null)
            {
                db.Users.Remove(user);
                await db.SaveChangesAsync();
            }
        }

        public async Task UpdateUserAsync(int id, string nume, string parola, string rol)
        {
            using var db = new ShopDbContext();

            var user = await db.Users.FindAsync(id);
            if (user == null) return;

            user.Username = nume;
            user.Role = rol;

            if (!string.IsNullOrWhiteSpace(parola))
            {
                user.PasswordSalt = PasswordHasher.GenerateSalt();
                user.PasswordHash = PasswordHasher.HashPassword(parola, user.PasswordSalt);
            }

            await db.SaveChangesAsync();
        }



    }
}
