namespace MHWApp.Library.Model
{
    public class Material
    {
        public int Id { get; set; }
        public MaterialType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public int IconId { get; set; }
        public MaterialIcon Icon { get; set; } = null!;

        public ICollection<MonsterMaterial> MonsterMaterials { get; set; } = [];
        public ICollection<SharedMonsterMaterial> SharedMonsterMaterial { get; set; } = [];
        public ICollection<MiscMaterial> MiscMaterials { get; set; } = [];
        public ICollection<WeaponMaterial> WeaponMaterials { get; set; } = [];
        public ICollection<ArmorMaterial> ArmorMaterials { get; set; } = [];
        public ICollection<HunterMaterial> HunterMaterials { get; set; } = [];
    }
}
