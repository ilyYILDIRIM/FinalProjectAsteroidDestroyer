using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace FinalProjectAsteroidDestroyer;

public class AsteroidManager
{
    List<Asteroid> asteroidler = new List<Asteroid>();
    Random random = new Random();
    float spawnZamani = 0f;
    float hiz = 3f;

    int sonHizArtisSkor = 0;
    int hizArtmaSayisi = 0;

    public int Guncelle(GameTime gameTime, int ekranGenislik, int ekranYukseklik, Rectangle gemiKutu, int skor, List<Mermi> mermiler)
    {
        int kazanilanSkor = 0;
        bool carptiMi = false;
        float gecenSure = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (skor >= sonHizArtisSkor + 100 && hizArtmaSayisi < 20)
        {
            sonHizArtisSkor += 100;
            hiz = hiz * 1.1f;
            hizArtmaSayisi++;
        }

        spawnZamani += gecenSure;
        if (spawnZamani > 0.8f)
        {
            spawnZamani = 0f;
            int x = random.Next(0, ekranGenislik - 120);
            asteroidler.Add(new Asteroid(x));
        }

        foreach (Asteroid ast in asteroidler)
        {
            ast.Guncelle((int)hiz, ekranYukseklik);

           if (ast.HasarKutusu.Intersects(gemiKutu))
            carptiMi = true;

            foreach (Mermi m in mermiler)
            {
                if (!m.Silindi && ast.MermiyeCarptiMi(m.Kutu))
                {
                    ast.HasarAl();
                    m.Silindi = true;
                }
            }
        }

        for (int i = asteroidler.Count - 1; i >= 0; i--)
        {
            if (asteroidler[i].Silindi)
            {
                // Mermiyle öldüyse 50, ekrandan çıktıysa 10
                if (asteroidler[i].Can <= 0)
                    kazanilanSkor += 50;
                else
                    kazanilanSkor += 10;

                asteroidler.RemoveAt(i);
            }
        }

        if (carptiMi)
            return -1;

        return kazanilanSkor;
    }

    public void Ciz(SpriteBatch spriteBatch, Texture2D meteorTexture)
    {
        foreach (Asteroid ast in asteroidler)
        {
            ast.Ciz(spriteBatch, meteorTexture);
        }
    }

    public void Resetle()
    {
        asteroidler.Clear();
        spawnZamani = 0f;
        hiz = 3f;
        sonHizArtisSkor = 0;
        hizArtmaSayisi = 0;
    }
}