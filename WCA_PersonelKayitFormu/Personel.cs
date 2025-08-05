using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WCA_PersonelKayitFormu
{

   public enum Unvan
    {
        Egitmen,
        SatisTemsilcisi,
        Developer,
        TakimLideri,
        Direktor,
        GenelMudur,
        Diger
    }
    //Salı gününe kadar yapmanızı istediklerim
    //Resim seçilebilmesi için Picturebox a tıklanıldığında bir dosya seçme ekranı açılsın ve sadece resimler seçilebilir olsun. oradan seçilen resim hem picturebox içerisinde görünsün hem de REsim propertysine değer atansın.
    
    //TcKimlikNo 11 karakterden fazla olmasın
    //Email adresinde mutlaka @ işareti olsun
    //Doğum tarihi bugünden sonrası olamasın.mümkün isebir çalışan en az 18 yaşını doldurmuş olarak kabul edilebilir.(Yıl bazlı kontrol yeterli)


   public class Personel
    {
        public string TcKimlikNo { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Email { get; set; }
        public string Telefon { get; set; }
        public Unvan Unvan { get; set; }
        public DateTime DogumTarihi { get; set; }
        //public string Resim { get; set; }//Dosya Yolu Saklanır.
        //public byte[] Resim { get; set; } //veritabanı için doğru yöntem
        public Image Resim { get; set; }

        public override string ToString()
        {
            return $"{this.Ad} {this.Soyad} -> {this.Unvan}";
        }

    }
}
