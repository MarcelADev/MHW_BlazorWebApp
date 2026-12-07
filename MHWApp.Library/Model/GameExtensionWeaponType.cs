namespace MHWApp.Library.Model
{
    public class GameExtensionWeaponType
    {
        public int GameExtensionId { get; set; }
        public GameExtension GameExtension { get; set; } = null!;

        public int WeaponTypeId { get; set; }
        public WeaponType WeaponType { get; set; } = null!;
    }
}