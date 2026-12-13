namespace Portfolio.Models;

public record Profile(
    string Name,
    string Title,
    string Tagline,
    string Location,
    IReadOnlyList<string> Bio,
    IReadOnlyList<string> Interests,
    IReadOnlyList<ContactLink> Contact,
    string? CvPdf,
    IReadOnlyList<TimelineEntry> Education,
    IReadOnlyList<TimelineEntry> Experience,
    IReadOnlyList<SkillGroup> Skills,
    IReadOnlyList<Language> Languages,
    Degree Degree);

public record ContactLink(string Label, string Url);

public record TimelineEntry(
    string Title,
    string Organization,
    string Period,
    string? Location,
    IReadOnlyList<string> Details);

public record SkillGroup(string Category, IReadOnlyList<string> Items);

public record Language(string Name, string Level);

public record Degree(
    string Name,
    string University,
    string Period,
    int TotalCredits,
    IReadOnlyList<Course> Courses);

public record Course(
    string Code,
    string Name,
    double Credits,
    int Year,
    string Term,
    string Category,
    string Description,
    string? Url = null,
    IReadOnlyList<string>? Tech = null,
    string? Status = null);
