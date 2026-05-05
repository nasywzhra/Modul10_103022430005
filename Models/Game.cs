namespace Modul10_103022430005.Models
{
    public class Game
    {
        public string Name { get; set; }
        public string Developer { get; set; }
        public int Tahun { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }
        public List<string> Platform { get; set; }
        public List<string> Mode { get; set; }
        public bool IsOnline { get; set; }
        public double Harga { get; set; }
    }
}
