namespace SınavDeneme.Models
{
    public class Bilgisayar
    {
        public int Id { get; set; }

        public string Ad { get; set; } = string.Empty;
        public string Gpu { get; set; } = string.Empty;
        public string Cpu { get; set; } = string.Empty;

        public int Ram { get; set; }

        public int Disk { get; set; }
        public float Fiyat { get; set; }
    }
}
