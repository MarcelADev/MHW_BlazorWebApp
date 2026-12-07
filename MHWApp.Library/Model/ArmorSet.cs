namespace MHWApp.Library.Model
{
    public class ArmorSet
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int? BonusId { get; set; }
        public ArmorBonus? Bonus { get; set; }

        public ICollection<Armor> Armors { get; set; } = [];
    }
}
