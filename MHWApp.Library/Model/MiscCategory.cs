namespace MHWApp.Library.Model
{
    public class MiscCategory
    {
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<MiscMaterial> Materials { get; set; } = [];
    }
}
