namespace MHWApp.Library.Model
{
    public class HunterArmor
    {
        public int HunterId { get; set; }
        public Hunter Hunter { get; set; } = null!;

        public int ArmorId { get; set; }
        public Armor Armor { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
