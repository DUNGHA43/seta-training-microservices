namespace AssetService.Model
{
    public class FolderShares
    {
        public int FolderId { get; set; }
        public int UserId { get; set; }
        public string AccessLevel { get; set; }
    }
}
