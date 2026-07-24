using GestionFormationsIA.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionFormationsIA.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Formation> Formations => Set<Formation>();
    public DbSet<CourseModule> Modules => Set<CourseModule>();
    public DbSet<LessonContent> LessonContents => Set<LessonContent>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Enrollment>().HasIndex(e => new { e.UserId, e.FormationId }).IsUnique();
        builder.Entity<Formation>().HasOne(f => f.Category).WithMany(c => c.Formations).HasForeignKey(f => f.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Formation>().HasOne(f => f.Trainer).WithMany(t => t.Formations).HasForeignKey(f => f.TrainerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<CourseModule>().HasOne(m => m.Formation).WithMany(f => f.Modules).HasForeignKey(m => m.FormationId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<LessonContent>().HasOne(c => c.Module).WithMany(m => m.Contents).HasForeignKey(c => c.ModuleId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<QuizQuestion>().HasOne(q => q.LessonContent).WithMany(c => c.Questions).HasForeignKey(q => q.LessonContentId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<QuizAnswer>().HasOne(a => a.QuizQuestion).WithMany(q => q.Answers).HasForeignKey(a => a.QuizQuestionId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Enrollment>().HasOne(e => e.Formation).WithMany(f => f.Enrollments).HasForeignKey(e => e.FormationId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Enrollment>().HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
