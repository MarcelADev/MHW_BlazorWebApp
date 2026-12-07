namespace MHWApp.Library.Model
{
    public class HunterMaterial
    {
        public int HunterId { get; set; }
        public Hunter Hunter { get; set; } = null!;

        public int MaterialId { get; set; }
        public Material Material { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
