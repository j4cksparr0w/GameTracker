namespace GameTracker.Business.Dtos;

public class GameReviewDto
{
    public string Username { get; set; } = "";
    public int? Rating { get; set; }
    public string? ReviewText { get; set; }
    public DateTime? ReviewedAt { get; set; }
}