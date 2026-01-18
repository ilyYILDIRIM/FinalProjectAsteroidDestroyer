using System.IO;

namespace FinalProjectAsteroidDestroyer;

public class SkorYoneticisi
{
    string dosyaYolu = "yuksekskor.txt";
    public int EnYuksekSkor = 0;

    public SkorYoneticisi()
    {
        Yukle();
    }

    public void Yukle()
    {
        if (File.Exists(dosyaYolu))
        {
            string icerik = File.ReadAllText(dosyaYolu);
            int.TryParse(icerik, out EnYuksekSkor);
        }
    }

    public void Kaydet(int skor)
    {
        if (skor > EnYuksekSkor)
        {
            EnYuksekSkor = skor;
            File.WriteAllText(dosyaYolu, EnYuksekSkor.ToString());
        }
    }
}