using Microsoft.AspNetCore.Identity;
using TeduBlog.Core.Domaind.Identity;

namespace TeduBlog.Data
{
    public class DataSeeder
    {
        public async Task SeedAsync(TeduBlogContext context) 
        {
            var passwordHasher = new PasswordHasher<AppUser>(); //1. Khởi tạo công cụ băm Mật Khẩu

            var rootAdminRoleId = Guid.NewGuid();
            if (!context.Roles.Any()) // Nghĩa câu này "Chưa có ai à?" Đúng thì thực hiện, Sai thì bỏ qua
            {
                await context.Roles.AddAsync(new AppRole() 
                { 
                    Id = rootAdminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    DisplayName = "Quản Trị Viên"
                });
                await context.SaveChangesAsync();
            }
            if (!context.Users.Any()) 
            {
                // 2. Tạo user rỗng trước
                var userId = Guid.NewGuid();
                var user = new AppUser()
                {
                    Id = userId,
                    FirstName = "Phu",
                    LastName = "Nguyen",
                    UserName = "admin",
                    Email = "admin@tedu.com.vn",
                    NormalizedEmail = "ADMIN@TEDU.COM.VN",
                    NormalizedUserName = "ADMIN",
                    IsActive = true,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    LockoutEnabled = false,
                    DateCreated = DateTime.Now
                };
                // 3. Băm mật khẩu và gán vào thuộc tính PasswordHash
                // Tham số thứ 1: user sở hữu mật khẩu
                // Tham số thứ 2: mật khẩu gốc muốn đặt
                user.PasswordHash = passwordHasher.HashPassword(user, "Admin@123$");
                await context.Users.AddAsync(user);
                await context.UserRoles.AddAsync(new IdentityUserRole<Guid>()
                {
                    RoleId = rootAdminRoleId,
                    UserId = userId,
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
