namespace SecureNotesApi.Models;

public class Note
{
    public int Id { get; set; }

    public string OwnerUsername { get; set; } = "";

    public string Text { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}