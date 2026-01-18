using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FinalProjectAsteroidDestroyer;

public class Background
{
    Texture2D texture;
    Rectangle kutu;

    public void Yukle(Texture2D tex, int ekranGenislik, int ekranYukseklik)
    {
        texture = tex;
        kutu = new Rectangle(0, 0, ekranGenislik, ekranYukseklik);
    }

    public void Ciz(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(texture, kutu, Color.White);
    }
}