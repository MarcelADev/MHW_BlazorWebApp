using MHWApp.Library.Model;

namespace MHWApp.Library.DTO
{
    public class CategoryCreateDTO
    {
        public required Category NewCategory { get; set; }
        public bool IsInventoryEntry { get; set; }
        public bool IsWeapon { get; set; }
        public bool IsArmor { get; set; }
    }
}
