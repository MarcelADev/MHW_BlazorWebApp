using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MHWApp.Library.Model
{
    public class Category
    {
        public required int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public int DisplayOrder { get; set; } = 9999;

        public CategoryType Type { get; set; }

        public Monster? Monster { get; set; }
        public MiscCategory? MiscCategory { get; set; }
        public ArmorSet? ArmorSet { get; set; }

        public ICollection<GameExtensionCategory> GameExtensions { get; set; } = [];

        [NotMapped] public InventoryEntryCategory? InventoryEntryCategory { get; set; }
        [NotMapped] public WeaponCategory? WeaponCategory { get; set; }
        [NotMapped] public ArmorCategory? ArmorCategory { get; set; }
    }
}
