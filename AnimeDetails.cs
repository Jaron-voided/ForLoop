namespace ForLoop;

internal class AnimeDetails
{
    public int MalId { get; set; }
    
    public string Title { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public Enums.AnimeType Type { get; set; }

    public Enums.AnimeStatus Status { get; set; }

    public double? Score { get; set; }

    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }

    public string? Synopsis { get; set; }

    public double? Rank { get; set; }

    public double? Popularity { get; set; }
    
    public string? Genres { get; set; }
    
    public Enums.AnimeRating Rating { get; set; }
    
    public double? Episodes { get; set; }

    public string? Season { get; set; }

    public double? Year { get; set; }

    public string? Streaming { get; set; }
}