namespace MHWApp.Library.Model
{
    public class ArmorMaterial
    {
        public int ArmorId { get; set; }
        public Armor Armor { get; set; } = null!;

        public int MaterialId { get; set; }
        public Material Material { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
