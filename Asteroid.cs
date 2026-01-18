using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FinalProjectAsteroidDestroyer;

public class Asteroid
{
    public Rectangle Kutu;
    public Rectangle HasarKutusu;
    public bool Silindi = false;
    public int Can = 3;

    float rotasyon = 0f;
    float rotasyonHizi = 0.02f;

    public Asteroid(int x)
    {
        Kutu = new Rectangle(x, -120, 120, 120);
        HasarKutusunuGuncelle();
    }

    void HasarKutusunuGuncelle()
    {
        int kucultme = (int)(Kutu.Width * 0.3f);
        HasarKutusu = new Rectangle(
            Kutu.X + kucultme / 2,
            Kutu.Y + kucultme / 2,
            Kutu.Width - kucultme,
            Kutu.Height - kucultme
        );
    }

    public void Guncelle(int hiz, int ekranYukseklik)
    {
        Kutu.Y += hiz;
        HasarKutusunuGuncelle();
        rotasyon += rotasyonHizi;

        if (Kutu.Y > ekranYukseklik)
            Silindi = true;
    }

    public void Ciz(SpriteBatch spriteBatch, Texture2D meteorTexture)
    {
        Vector2 origin = new Vector2(meteorTexture.Width / 2, meteorTexture.Height / 2);
        Vector2 pozisyon = new Vector2(Kutu.X + Kutu.Width / 2, Kutu.Y + Kutu.Height / 2);
        float scale = (float)Kutu.Width / meteorTexture.Width;

        spriteBatch.Draw(
            meteorTexture,
            pozisyon,
            null,
            Color.White,
            rotasyon,
            origin,
            scale,
            SpriteEffects.None,
            0f
        );
    }

    public bool GemiyeCarptiMi(Rectangle gemiKutu)
    {
        return HasarKutusu.Intersects(gemiKutu);
    }

    public bool MermiyeCarptiMi(Rectangle mermiKutu)
    {
        return HasarKutusu.Intersects(mermiKutu);
    }

    public void HasarAl()
    {
        Can--;
        if (Can <= 0)
            Silindi = true;
    }
}