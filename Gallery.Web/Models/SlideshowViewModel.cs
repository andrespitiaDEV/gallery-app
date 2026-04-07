namespace Gallery.Web.Models
{
    public class SlideshowViewModel
    {
        public int Interval { get; set; } = 3;
        public Guid CategoryId { get; set; }
    }
}
