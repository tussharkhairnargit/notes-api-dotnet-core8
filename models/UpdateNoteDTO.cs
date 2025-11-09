namespace noteapp.models
{
    public class UpdateNoteDTO
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public required string Content { get; set; }
    }
}
