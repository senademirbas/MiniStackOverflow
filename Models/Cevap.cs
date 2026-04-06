namespace MiniStackOverflow.Models
{
    public class Cevap
    {
        public int Id { get; set; }
        public string Icerik { get; set; }
        public DateTime OlusturulmaTarihi { get; set; }
        public int Kullanici_Fk { get; set; }
        public int Soru_Fk { get; set; }
    }
}
