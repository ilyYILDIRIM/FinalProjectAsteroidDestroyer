using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace FinalProjectAsteroidDestroyer;

public class MermiManager
{
    List<Mermi> mermiler = new List<Mermi>();
    float atesZamani = 0f;
    float atesBekleme = 0.1f;

    public void Guncelle(GameTime gameTime, Rectangle gemiKutu, Gemi gemi)
    {
        float gecenSure = (float)gameTime.ElapsedGameTime.TotalSeconds;
        KeyboardState klavye = Keyboard.GetState();

        atesZamani += gecenSure;

        if (klavye.IsKeyDown(Keys.Space) && atesZamani >= atesBekleme && gemi.AtesEdebilirMi())
        {
            atesZamani = 0f;
            int mermiX = gemiKutu.X + gemiKutu.Width / 2 - 2;
            int mermiY = gemiKutu.Y;
            mermiler.Add(new Mermi(mermiX, mermiY));
            gemi.AtesEtti();
        }

        foreach (Mermi m in mermiler)
        {
            m.Guncelle();
        }

        for (int i = mermiler.Count - 1; i >= 0; i--)
        {
            if (mermiler[i].Silindi)
                mermiler.RemoveAt(i);
        }
    }

    public List<Mermi> MermileriAl()
    {
        return mermiler;
    }

    public void Ciz(SpriteBatch spriteBatch, Texture2D pixel)
    {
        foreach (Mermi m in mermiler)
        {
            m.Ciz(spriteBatch, pixel);
        }
    }

    public void Resetle()
    {
        mermiler.Clear();
        atesZamani = 0f;
    }
}