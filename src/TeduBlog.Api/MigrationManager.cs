using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TeduBlog.Data;

namespace TeduBlog.Api
{
    public static class MigrationManager
    {
        /// <summary>
        /// Code Auto Update Database (tự update Database mà không cần chạy lệnh nữa)
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public static WebApplication MigrateDatabase(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                using (var context = scope.ServiceProvider.GetRequiredService<TeduBlogContext>())
                {
                    context.Database.Migrate();
                    new DataSeeder().SeedAsync(context).Wait();
                }
            }
            return app;
        }
    } 
}
