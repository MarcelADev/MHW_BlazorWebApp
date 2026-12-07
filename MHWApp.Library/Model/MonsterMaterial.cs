namespace MHWApp.Library.Model
{
    public class MonsterMaterial
    {
        public int MaterialId { get; set; }
        public Material Material { get; set; } = null!;

        public int MonsterId { get; set; }
        public Monster Monster { get; set; } = null!;

        public int BaseMonsterMaterialId { get; set; }
        public BaseMonsterMaterial BaseMonsterMaterial { get; set; } = null!;

        public bool IsInheritedMaterial { get; set; }
    }
}
