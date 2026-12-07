namespace MHWApp.Library.Model
{
    public class MiscMaterial
    {
        public int MaterialId { get; set; }
        public Material Material { get; set; } = null!;

        public int MiscCategoryId { get; set; }
        public MiscCategory MiscCategory { get; set; } = null!;

        public ICollection<GameExtensionMiscMaterial> GameExtensions { get; set; } = [];
    }
}
