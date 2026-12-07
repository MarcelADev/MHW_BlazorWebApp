namespace MHWApp.Library.Model
{
    public class GameExtensionCategory
    {
        public int GameExtensionId { get; set; }
        public GameExtension GameExtension { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
