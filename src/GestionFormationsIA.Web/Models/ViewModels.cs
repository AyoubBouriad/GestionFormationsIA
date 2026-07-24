namespace GestionFormationsIA.Web.Models;

public class HomeViewModel
{
    public IReadOnlyList<Formation> FeaturedFormations { get; init; } = [];
    public int FormationCount { get; init; }
    public int ModuleCount { get; init; }
    public int LearnerCount { get; init; }
    public int QuizCount { get; init; }
}

public class CatalogViewModel
{
    public IReadOnlyList<Formation> Formations { get; init; } = [];
    public IReadOnlyList<Category> Categories { get; init; } = [];
    public string Search { get; init; } = "";
    public int? CategoryId { get; init; }
}

public record ChartPoint(string Label, int Value);

public class AdminDashboardViewModel
{
    public int FormationCount { get; init; }
    public int TrainerCount { get; init; }
    public int CategoryCount { get; init; }
    public int ModuleCount { get; init; }
    public int LearnerCount { get; init; }
    public int EnrollmentCount { get; init; }
    public int CourseCount { get; init; }
    public int ExerciseCount { get; init; }
    public int QuizCount { get; init; }
    public IReadOnlyList<ChartPoint> FormationsByCategory { get; init; } = [];
    public IReadOnlyList<ChartPoint> EnrollmentsByFormation { get; init; } = [];
    public IReadOnlyList<ChartPoint> EnrollmentsByMonth { get; init; } = [];
    public IReadOnlyList<Enrollment> RecentEnrollments { get; init; } = [];
}

public class LearnerSpaceViewModel
{
    public string DisplayName { get; init; } = "";
    public string Email { get; init; } = "";
    public IReadOnlyList<Enrollment> Enrollments { get; init; } = [];
    public CourseModule? SuggestedModule { get; init; }
}

public class AvatarPageViewModel
{
    public required CourseModule Module { get; init; }
    public bool IsConfigured { get; init; }
    public string? AgentId { get; init; }
    public string ConfigurationMessage { get; init; } = "";
}
