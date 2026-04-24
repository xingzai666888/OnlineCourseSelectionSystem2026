using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineCourseSelectionSystem.Models;

namespace OnlineCourseSelectionSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Course>(entity =>
        {
            entity.HasOne(c => c.Teacher)
                .WithMany(u => u.TeachingCourses)
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Enrollment>(entity =>
        {
            entity.HasOne(e => e.Student)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.StudentId, e.CourseId })
                .IsUnique();
        });

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);
        });
    }
}

public class DbInitializer
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        Task.Run(async () =>
        {
            var roles = new[] { "Teacher", "Student" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if (await userManager.FindByEmailAsync("teacher1@test.com") == null)
            {
                var teacher1 = new ApplicationUser
                {
                    UserName = "teacher1@test.com",
                    Email = "teacher1@test.com",
                    Name = "张老师",
                    Role = UserRole.Teacher
                };
                await userManager.CreateAsync(teacher1, "123456");
                await userManager.AddToRoleAsync(teacher1, "Teacher");
            }

            if (await userManager.FindByEmailAsync("teacher2@test.com") == null)
            {
                var teacher2 = new ApplicationUser
                {
                    UserName = "teacher2@test.com",
                    Email = "teacher2@test.com",
                    Name = "李老师",
                    Role = UserRole.Teacher
                };
                await userManager.CreateAsync(teacher2, "123456");
                await userManager.AddToRoleAsync(teacher2, "Teacher");
            }

            if (await userManager.FindByEmailAsync("student1@test.com") == null)
            {
                var student1 = new ApplicationUser
                {
                    UserName = "student1@test.com",
                    Email = "student1@test.com",
                    Name = "王小明",
                    Role = UserRole.Student
                };
                await userManager.CreateAsync(student1, "123456");
                await userManager.AddToRoleAsync(student1, "Student");
            }

            if (await userManager.FindByEmailAsync("student2@test.com") == null)
            {
                var student2 = new ApplicationUser
                {
                    UserName = "student2@test.com",
                    Email = "student2@test.com",
                    Name = "李小红",
                    Role = UserRole.Student
                };
                await userManager.CreateAsync(student2, "123456");
                await userManager.AddToRoleAsync(student2, "Student");
            }

            if (await userManager.FindByEmailAsync("student3@test.com") == null)
            {
                var student3 = new ApplicationUser
                {
                    UserName = "student3@test.com",
                    Email = "student3@test.com",
                    Name = "赵小刚",
                    Role = UserRole.Student
                };
                await userManager.CreateAsync(student3, "123456");
                await userManager.AddToRoleAsync(student3, "Student");
            }
        }).Wait();

        using var scope = serviceProvider.CreateScope();
        var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

        if (context.Courses.Any()) return;

        var teacher1User = userManager.FindByEmailAsync("teacher1@test.com").Result;
        var teacher2User = userManager.FindByEmailAsync("teacher2@test.com").Result;

        var courses = new[]
        {
            new Course
            {
                Name = "高等数学",
                Description = "大学数学基础课程，包括微积分、线性代数等内容",
                Credits = 4.0,
                Schedule = "周一 08:00-10:00",
                Location = "教学楼A101",
                Capacity = 50,
                TeacherId = teacher1User?.Id ?? ""
            },
            new Course
            {
                Name = "大学英语",
                Description = "提高英语听说读写能力，为四六级考试做准备",
                Credits = 3.0,
                Schedule = "周二 10:00-12:00",
                Location = "外语楼301",
                Capacity = 40,
                TeacherId = teacher1User?.Id ?? ""
            },
            new Course
            {
                Name = "计算机基础",
                Description = "计算机基本原理和Office软件应用",
                Credits = 2.0,
                Schedule = "周三 14:00-16:00",
                Location = "实验楼201",
                Capacity = 35,
                TeacherId = teacher2User?.Id ?? ""
            },
            new Course
            {
                Name = "数据结构",
                Description = "学习各种数据结构和算法，为编程打下基础",
                Credits = 4.0,
                Schedule = "周四 08:00-10:00",
                Location = "实验楼301",
                Capacity = 30,
                TeacherId = teacher2User?.Id ?? ""
            },
            new Course
            {
                Name = "体育课",
                Description = "体育锻炼和健康教育",
                Credits = 1.0,
                Schedule = "周五 16:00-18:00",
                Location = "体育馆",
                Capacity = 60,
                TeacherId = teacher1User?.Id ?? ""
            }
        };

        context.Courses.AddRange(courses);
        context.SaveChanges();
    }
}