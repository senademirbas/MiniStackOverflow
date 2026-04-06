namespace MiniStackOverflow.Models
{
    public class Soru
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }
        
        public int Kullanici_Fk { get; set; }
        public int Kategori_Fk { get; set; }
    }
}
