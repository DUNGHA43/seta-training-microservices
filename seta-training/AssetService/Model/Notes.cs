namespace AssetService.Model
{
    public class Notes
    {
        public int NoteId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string FolderId { get; set; }
        public int OwnerId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
