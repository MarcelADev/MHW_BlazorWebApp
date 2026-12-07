namespace MHWApp.Library.Model
{
    public class SharedMonsterMaterial
    {
        public int MaterialId { get; set; }
        public Material Material { get; set; } = null!;

        public ICollection<MonsterSharedMonsterMaterial> Monsters { get; set; } = [];
    }
}
