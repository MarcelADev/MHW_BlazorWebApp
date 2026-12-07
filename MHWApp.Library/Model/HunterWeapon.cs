namespace MHWApp.Library.Model
{
    public class HunterWeapon
    {
        public int HunterId { get; set; }
        public Hunter Hunter { get; set; } = null!;

        public int WeaponId { get; set; }
        public Weapon Weapon { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
