using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GestionFormationsIA.Web.Models;

public class ApplicationUser : IdentityUser { }

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name = "Nom")] public string Name { get; set; } = "";
    [StringLength(500)] public string? Description { get; set; }
    public ICollection<Formation> Formations { get; set; } = [];
}

public class Trainer
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string LastName { get; set; } = "";
    [Required, StringLength(80)] public string FirstName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [StringLength(1000)] public string? Biography { get; set; }
    [Required, StringLength(120)] public string Specialty { get; set; } = "";
    [Url] public string? PhotoUrl { get; set; }
    public ICollection<Formation> Formations { get; set; } = [];
    public string FullName => $"{FirstName} {LastName}";
}

public class Formation
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    [DataType(DataType.Date)] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Range(1, 1000)] public int DurationHours { get; set; }
    [Required, StringLength(50)] public string Level { get; set; } = "Débutant";
    [Url] public string? ImageUrl { get; set; }
    [Display(Name = "Catégorie")] public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [Display(Name = "Formateur")] public int TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
    public ICollection<CourseModule> Modules { get; set; } = [];
    public ICollection<Enrollment> Enrollments { get; set; } = [];
}

public class CourseModule
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = "";
    [Required, StringLength(1500)] public string Description { get; set; } = "";
    [Range(1, 100)] public int Order { get; set; }
    [Range(1, 1000)] public int DurationMinutes { get; set; }
    public int FormationId { get; set; }
    public Formation? Formation { get; set; }
    public ICollection<LessonContent> Contents { get; set; } = [];
}

public enum LessonContentType { Cours, Exercice, Quiz }

public class LessonContent
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Title { get; set; } = "";
    [StringLength(1000)] public string? Description { get; set; }
    [Required] public string Content { get; set; } = "";
    public LessonContentType Type { get; set; }
    public int ModuleId { get; set; }
    public CourseModule? Module { get; set; }
    public ICollection<QuizQuestion> Questions { get; set; } = [];
}

public class QuizQuestion
{
    public int Id { get; set; }
    [Required, StringLength(500)] public string QuestionText { get; set; } = "";
    public int LessonContentId { get; set; }
    public LessonContent? LessonContent { get; set; }
    public ICollection<QuizAnswer> Answers { get; set; } = [];
}

public class QuizAnswer
{
    public int Id { get; set; }
    [Required, StringLength(300)] public string AnswerText { get; set; } = "";
    public bool IsCorrect { get; set; }
    public int QuizQuestionId { get; set; }
    public QuizQuestion? QuizQuestion { get; set; }
}

public class Enrollment
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    public int FormationId { get; set; }
    public Formation? Formation { get; set; }
    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
}
