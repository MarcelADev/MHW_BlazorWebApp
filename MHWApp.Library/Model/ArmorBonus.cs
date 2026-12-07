namespace MHWApp.Library.Model
{
    public class ArmorBonus
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string Description { get; set; } = string.Empty;

        public ICollection<ArmorSet> ArmorSets { get; set; } = [];
        public ICollection<Armor> Armors { get; set; } = [];
    }
}
