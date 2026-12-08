using MHWApp.Library.Model.Interface;
using System.ComponentModel.DataAnnotations;

namespace MHWApp.Library.Model
{
    public class GameExtension : IName
    {
        public required int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        public ICollection<GameExtensionCategory> Categories { get; set; } = [];
        public ICollection<GameExtensionMiscMaterial> MiscMaterials { get; set; } = [];
        public ICollection<GameExtensionWeaponType> WeaponTypes { get; set; } = [];
    }
}
