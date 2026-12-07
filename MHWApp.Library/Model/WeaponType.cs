using System.ComponentModel.DataAnnotations;

namespace MHWApp.Library.Model
{
    public class WeaponType
    {
        public required int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public ICollection<GameExtensionWeaponType> GameExtensions { get; set; } = [];
    }
}