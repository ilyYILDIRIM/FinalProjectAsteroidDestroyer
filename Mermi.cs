using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FinalProjectAsteroidDestroyer;

public class Mermi
{
    public Rectangle Kutu;
    public bool Silindi = false;
    int hiz = 16;

    public Mermi(int x, int y)
    {
        Kutu = new Rectangle(x, y, 5, 15);
    }

    public void Guncelle()
    {
        Kutu.Y -= hiz;

        if (Kutu.Y < -15)
            Silindi = true;
    }

    public void Ciz(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Kutu, Color.Yellow);
    }
}