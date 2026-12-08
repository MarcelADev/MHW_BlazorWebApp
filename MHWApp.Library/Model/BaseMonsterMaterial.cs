using MHWApp.Library.Model.Interface;

namespace MHWApp.Library.Model
{
    public class BaseMonsterMaterial
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<MonsterMaterial> MonsterMaterials { get; set; } = [];
    }
}
