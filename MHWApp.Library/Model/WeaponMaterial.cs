namespace MHWApp.Library.Model
{
    public class WeaponMaterial
    {
        public int WeaponId { get; set; }
        public Weapon Weapon { get; set; } = null!;

        public int MaterialId { get; set; }
        public Material Material { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
