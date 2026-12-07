namespace MHWApp.Library.Model
{
    public class Weapon
    {
        public required int Id { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public required int WeaponTypeId { get; set; }
        public WeaponType? WeaponType { get; set; }

        public int? PredecessorId { get; set; }
        public Weapon? Predecessor { get; set; }

        public int WeaponTier { get; set; } = 1;

        public ICollection<WeaponMaterial> Materials { get; set; } = [];
    }
}
