namespace MHWApp.Library.Model
{
    public class Monster
    {
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int? EvolutionOf { get; set; }
        public Monster? EvolutionParent { get; set; }
        public ICollection<Monster> Evolutions { get; set; } = [];

        public ICollection<MonsterMaterial> Materials { get; set; } = [];
        public ICollection<MonsterSharedMonsterMaterial> SharedMaterials { get; set; } = [];
        public ICollection<LootTable> LootTables { get; set; } = [];
    }
}
