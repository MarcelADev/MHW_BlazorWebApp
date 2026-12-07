namespace MHWApp.Library.Model
{
    public class GameExtensionMiscMaterial
    {
        public int GameExtensionId { get; set; }
        public GameExtension GameExtension { get; set; } = null!;

        public int MiscellaneousMaterialId { get; set; }
        public MiscMaterial MiscellaneousMaterial { get; set; } = null!;
    }
}