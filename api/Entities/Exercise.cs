namespace api.Entities;

/// <summary>Stored exercise catalog item.</summary>
public class Exercise
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Category { get; set; }
    public string? Difficulty { get; set; }
    public string? Type { get; set; }
    public int? DurationMinutes { get; set; }
    public int? Calories { get; set; }
    public string? Intensity { get; set; }
    public List<string> Equipment { get; set; } = [];
    public List<string> TargetMuscles { get; set; } = [];
    public string? Instructions { get; set; }
    public List<string> Steps { get; set; } = [];
    public List<string> Tips { get; set; } = [];
    public List<string> Warnings { get; set; } = [];
    public List<string> Benefits { get; set; } = [];
    public string? Notes { get; set; }
    public string? ThumbnailUrl { get; set; }
    public List<string> Images { get; set; } = [];
    public string? VideoUrl { get; set; }
    public List<string> Tags { get; set; } = [];
    public string? Metadata { get; set; }
    public bool IsPremium { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
