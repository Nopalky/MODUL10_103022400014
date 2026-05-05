using System.Security.Cryptography.X509Certificates;

namespace MODUL10_103022400014
{
    public class Game
    {
        private int Id;
        private string Nama;
        private string Developer;
        private int TahunRilis;
        private string Genre;
        private double Rating;
        private string[] Platform;
        private string[] Mode;
        private Boolean IsOnline;
        private int Harga;
        public Game(int Id, string Nama, string Developer, int TahunRilis, string Genre, double Rating, string[] Platform, string[] Mode, Boolean IsOnline, int Harga) {
            this.Id = Id;
            this.Nama = Nama;
            this.Developer = Developer;
            this.TahunRilis = TahunRilis;
            this.Genre = Genre;
            this.Rating = Rating;
            this.Platform = Platform;
            this.Mode = Mode;
            this.IsOnline = IsOnline;
            this.Harga = Harga;
        }

        public int getId() {
            return this.Id;
        }
    }
}
