using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TeduBlog.Core.Domaind.Content;
using TeduBlog.Core.Domaind.Identity;

namespace TeduBlog.Data
{
    public class TeduBlogContext : IdentityDbContext<AppUser, AppRole, Guid>
    {
        public TeduBlogContext(DbContextOptions options) : base(options)
        {
        }

        /// <summary>
        /// Khai báo từng bảng có tên tương ứng với từng class đã khai báo trong file Content
        /// </summary>
        //Bảng Post
        public DbSet<Post> Posts { get; set; }
        //Bảng PostCategories
        public DbSet<PostCategory> PostCategories { get; set; }
        //Bảng PostTags
        public DbSet<PostTag> PostTags { get; set; }
        //Bảng Tags
        public DbSet<Tag> Tags { get; set; }
        //Bảng PostActivitiesLog
        public DbSet<PostActivityLog> PostActivitiesLog { get; set; }
        //Bảng Series
        public DbSet<Series> Series { get; set; }
        //Bảng PostInSeries
        public DbSet<PostInSeries> PostInSeries { get; set; }

        /// <summary>
        /// Customize lại tên của các bảng mặc định của hệ thống ASP.NET Core Identity
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("AppUserClaims").HasKey(x => x.Id);

            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("AppRoleClaims")
            .HasKey(x => x.Id);

            builder.Entity<IdentityUserLogin<Guid>>().ToTable("AppUserLogins").HasKey(x => x.UserId);

            builder.Entity<IdentityUserRole<Guid>>().ToTable("AppUserRoles")
            .HasKey(x => new { x.RoleId, x.UserId });

            builder.Entity<IdentityUserToken<Guid>>().ToTable("AppUserTokens")
               .HasKey(x => new { x.UserId });
        }

        /// <summary>
        /// Thực hiện chức năng Tự động hóa việc ghi nhận thời gian (Auditing) cho dữ liệu.
        /// </summary>
        //public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        //{
        //    //Lọc ra các đối tượng có sự thay đổi
        //    var entries = ChangeTracker
        //       .Entries()
        //       .Where(e => e.State == EntityState.Added);

        //    //Thực hiện vòng lặp để kiểm tra những thằng ở trên có trường DateCreated và ModifiedDate bị thay đổi không
        //    foreach (var entityEntry in entries)
        //    {
        //        //Nếu đối tượng đang được Thêm mới VÀ có cột tên là DateCreated. (Tự động update và đó với thời gian hiện tại DatetimeNow)
        //        var dateCreatedProp = entityEntry.Entity.GetType().GetProperty("DateCreated");
        //        if (entityEntry.State == EntityState.Added
        //            && dateCreatedProp != null)
        //        {
        //            dateCreatedProp.SetValue(entityEntry.Entity, DateTime.Now);
        //        }
        //        //Nếu đối tượng đang được Sửa (Modified) VÀ có cột tên là ModifiedDate. (Tự động update và đó với thời gian hiện tại DatetimeNow)
        //        var modifiedDateProp = entityEntry.Entity.GetType().GetProperty("ModifiedDate");
        //        if (entityEntry.State == EntityState.Modified
        //            && modifiedDateProp != null)
        //        {
        //            modifiedDateProp.SetValue(entityEntry.Entity, DateTime.Now);
        //        }
        //    }
        //    //Lưu lại trên DB
        //    return base.SaveChangesAsync(cancellationToken);
        //}
    }
}
