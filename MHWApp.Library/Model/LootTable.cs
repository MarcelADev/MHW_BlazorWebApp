namespace MHWApp.Library.Model
{
    public class LootTable
    {
        public int MonsterId { get; set; }
        public Monster Monster { get; set; } = null!;

        public int Difficulty { get; set; } = 1;

        public int One { get; set; }
        public int Two { get; set; }
        public int Three { get; set; }
        public int Four { get; set; }
        public int Five { get; set; }
        public int Six { get; set; }
        public int Seven { get; set; }
        public int Eight { get; set; }
        public int Nine { get; set; }
        public int Ten { get; set; }
        public int Eleven { get; set; }
        public int Twelve { get; set; }
        public int HeadBroken { get; set; }
        public int LegBroken { get; set; }
        public int TailBroken { get; set; }
    }
}
