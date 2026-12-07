namespace MHWApp.Library.Model
{
    public class Armor
    {
        public required int Id { get; set; }

        public int ArmorSetId { get; set; }
        public ArmorSet ArmorSet { get; set; } = null!;

        public int? BonusId { get; set; }
        public ArmorBonus? Bonus { get; set; }

        public required string Name { get; set; }

        public ICollection<ArmorMaterial> Materials { get; set; } = [];

        [System.ComponentModel.DataAnnotations.Schema.NotMapped] public bool NamePrefix { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.NotMapped] public int ArmorCategoryId { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.NotMapped] public ArmorCategory? ArmorCategory { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.NotMapped] public int GameExtensionId { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.NotMapped] public GameExtension? GameExtension { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.NotMapped] public int Order { get; set; }
    }
}
