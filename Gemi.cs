using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FinalProjectAsteroidDestroyer;

public class Gemi
{
    public Rectangle Kutu;
    public Rectangle HasarKutusu;
    int normalHiz = 5;
    int hizliHiz = 10;

    public float Stamina = 100f;
    float maxStamina = 100f;
    float staminaAzalma = 30f;
    float staminaYenilenme = 20f;

    public float Isinma = 0f;
    float maxIsinma = 100f;
    float isinmaArtis = 10f;
    float isinmaAzalma = 25f;
    public bool AsiriIsinmis = false;

    public Gemi(int ekranGenislik, int ekranYukseklik)
    {
        int x = ekranGenislik / 2 - 50;
        int y = ekranYukseklik - 120;
        Kutu = new Rectangle(x, y, 100, 100);
        HasarKutusunuGuncelle();
    }

    void HasarKutusunuGuncelle()
    {
        
        int kucultme = Kutu.Width / 2;
        HasarKutusu = new Rectangle(
            Kutu.X + kucultme / 2,
            Kutu.Y + kucultme / 2,
            Kutu.Width - kucultme,
            Kutu.Height - kucultme
        );
    }

    public void Guncelle(int ekranGenislik, float gecenSure)
    {
        KeyboardState klavye = Keyboard.GetState();

        int hiz = normalHiz;
        bool shiftBasili = klavye.IsKeyDown(Keys.LeftShift) || klavye.IsKeyDown(Keys.RightShift);

        if (shiftBasili && Stamina > 0)
        {
            hiz = hizliHiz;
            Stamina -= staminaAzalma * gecenSure;
            if (Stamina < 0)
                Stamina = 0;
        }
        else
        {
            Stamina += staminaYenilenme * gecenSure;
            if (Stamina > maxStamina)
                Stamina = maxStamina;
        }

        Isinma -= isinmaAzalma * gecenSure;
        if (Isinma < 0)
            Isinma = 0;

        if (AsiriIsinmis && Isinma <= 0)
            AsiriIsinmis = false;

        if (klavye.IsKeyDown(Keys.A) && Kutu.X > 0)
            Kutu.X -= hiz;

        if (klavye.IsKeyDown(Keys.D) && Kutu.X < ekranGenislik - Kutu.Width)
            Kutu.X += hiz;

        HasarKutusunuGuncelle();
    }

    public bool AtesEdebilirMi()
    {
        if (AsiriIsinmis)
            return false;

        return true;
    }

    public void AtesEtti()
    {
        Isinma += isinmaArtis;
        if (Isinma >= maxIsinma)
        {
            Isinma = maxIsinma;
            AsiriIsinmis = true;
        }
    }

    public void Ciz(SpriteBatch spriteBatch, Texture2D gemiTexture)
    {
        spriteBatch.Draw(gemiTexture, Kutu, Color.White);
    }

    public void StaminaCiz(SpriteBatch spriteBatch, Texture2D pixel)
    {
        int kalinlik = 2;

        Rectangle staminaArkaPlan = new Rectangle(10, 10, 200, 25);
        spriteBatch.Draw(pixel, staminaArkaPlan, Color.DarkGray);

        int staminaGenislik = (int)(200 * (Stamina / 100f));
        Rectangle staminaBar = new Rectangle(10, 10, staminaGenislik, 25);
        spriteBatch.Draw(pixel, staminaBar, Color.LimeGreen);

        spriteBatch.Draw(pixel, new Rectangle(10, 10, 200, kalinlik), Color.White);
        spriteBatch.Draw(pixel, new Rectangle(10, 35 - kalinlik, 200, kalinlik), Color.White);
        spriteBatch.Draw(pixel, new Rectangle(10, 10, kalinlik, 25), Color.White);
        spriteBatch.Draw(pixel, new Rectangle(210 - kalinlik, 10, kalinlik, 25), Color.White);

        Rectangle isinmaArkaPlan = new Rectangle(10, 45, 200, 25);
        spriteBatch.Draw(pixel, isinmaArkaPlan, Color.DarkGray);

        int isinmaGenislik = (int)(200 * (Isinma / 100f));
        Rectangle isinmaBar = new Rectangle(10, 45, isinmaGenislik, 25);
        Color isinmaRenk = AsiriIsinmis ? Color.DarkRed : Color.Red;
        spriteBatch.Draw(pixel, isinmaBar, isinmaRenk);

        spriteBatch.Draw(pixel, new Rectangle(10, 45, 200, kalinlik), Color.White);
        spriteBatch.Draw(pixel, new Rectangle(10, 70 - kalinlik, 200, kalinlik), Color.White);
        spriteBatch.Draw(pixel, new Rectangle(10, 45, kalinlik, 25), Color.White);
        spriteBatch.Draw(pixel, new Rectangle(210 - kalinlik, 45, kalinlik, 25), Color.White);
    }

    public void Resetle(int ekranGenislik, int ekranYukseklik)
    {
        Kutu.X = ekranGenislik / 2 - 50;
        Kutu.Y = ekranYukseklik - 120;
        HasarKutusunuGuncelle();
        Stamina = 100f;
        Isinma = 0f;
        AsiriIsinmis = false;
    }
}