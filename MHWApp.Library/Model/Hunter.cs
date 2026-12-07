namespace MHWApp.Library.Model
{
    public class Hunter
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Player User { get; set; } = null!;

        public int SessionId { get; set; }
        public Session Session { get; set; } = null!;

        public int WeaponTypeId { get; set; }
        public WeaponType WeaponType { get; set; } = null!;

        public ICollection<HunterMaterial> Materials { get; set; } = [];
        public ICollection<HunterWeapon> Weapons { get; set; } = [];
        public ICollection<HunterArmor> Armors { get; set; } = [];
    }
}
