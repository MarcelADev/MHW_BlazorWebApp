namespace MHWApp.Library.Model
{
    public class MaterialIcon
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public byte[]? Image { get; set; }

        public ICollection<Material> Materials { get; set; } = [];
    }
}
