namespace Gallery.Web.Models
{
    public class CreateContentViewModel
    {
        public Guid CategoryId { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Type { get; set; }
        public string ThumbnailUrl { get; set; }
    }
}
