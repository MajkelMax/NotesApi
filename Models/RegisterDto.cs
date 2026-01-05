using System.ComponentModel.DataAnnotations;

namespace NotesApi.Models
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class NoteDto
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;
    }

    public class CreateNoteDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;
    }

    public class UpdateNoteDto
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}