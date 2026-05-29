using SecureNotesApi.Models;

namespace SecureNotesApi.Services;

public class DataStore
{
    public List<UserAccount> Users { get; } = new()
    {
        new UserAccount
        {
            Id = 1,
            Username = "denis",
            Password = "12345"
        },
        new UserAccount
        {
            Id = 2,
            Username = "student",
            Password = "password"
        }
    };

    public List<Note> Notes { get; } = new()
    {
        new Note
        {
            Id = 1,
            OwnerUsername = "denis",
            Text = "First private note for Denis"
        },
        new Note
        {
            Id = 2,
            OwnerUsername = "student",
            Text = "Example note for another user"
        }
    };

    public int GetNextNoteId()
    {
        if (Notes.Count == 0)
            return 1;

        return Notes.Max(n => n.Id) + 1;
    }
}