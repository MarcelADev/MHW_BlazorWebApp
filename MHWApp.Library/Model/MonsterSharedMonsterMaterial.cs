namespace MHWApp.Library.Model
{
    public class MonsterSharedMonsterMaterial
    {
        public int MonsterId { get; set; }
        public Monster Monster { get; set; } = null!;

        public int SharedMonsterMaterialId { get; set; }
        public SharedMonsterMaterial SharedMonsterMaterial { get; set; } = null!;
    }
}
