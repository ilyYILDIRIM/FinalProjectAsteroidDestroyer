using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FinalProjectAsteroidDestroyer;

public class Game1 : Game
{
    GraphicsDeviceManager graphics;
    SpriteBatch spriteBatch;
    Texture2D pixel;
    Texture2D meteorTexture;
    Texture2D gemiTexture;

    Background background;
    Gemi gemi;
    AsteroidManager asteroidManager;
    MermiManager mermiManager;
    SkorYoneticisi skorYoneticisi;

    int skor = 0;
    bool oyunBitti = false;

    int ekranGenislik = 800;
    int ekranYukseklik = 600;

    public Game1()
    {
        graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
    }

    protected override void Initialize()
    {
        graphics.PreferredBackBufferWidth = 800;
        graphics.PreferredBackBufferHeight = 600;
        graphics.IsFullScreen = false;
        graphics.ApplyChanges();

        ekranGenislik = 800;
        ekranYukseklik = 600;

        background = new Background();
        gemi = new Gemi(ekranGenislik, ekranYukseklik);
        asteroidManager = new AsteroidManager();
        mermiManager = new MermiManager();
        skorYoneticisi = new SkorYoneticisi();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);

        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });

        meteorTexture = Content.Load<Texture2D>("meteor");
        gemiTexture = Content.Load<Texture2D>("spaceship");
        background.Yukle(Content.Load<Texture2D>("background"), ekranGenislik, ekranYukseklik);
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState klavye = Keyboard.GetState();
        float gecenSure = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (klavye.IsKeyDown(Keys.Escape))
            Exit();

        if (oyunBitti)
        {
            if (klavye.IsKeyDown(Keys.R))
            {
                gemi.Resetle(ekranGenislik, ekranYukseklik);
                asteroidManager.Resetle();
                mermiManager.Resetle();
                skor = 0;
                oyunBitti = false;
            }
            return;
        }

        gemi.Guncelle(ekranGenislik, gecenSure);
        mermiManager.Guncelle(gameTime, gemi.Kutu, gemi);

        int sonuc = asteroidManager.Guncelle(gameTime, ekranGenislik, ekranYukseklik, gemi.HasarKutusu, skor, mermiManager.MermileriAl());
        if (sonuc == -1)
        {
            oyunBitti = true;
            skorYoneticisi.Kaydet(skor);
        }
        else
            skor += sonuc;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        spriteBatch.Begin();

        background.Ciz(spriteBatch);
        gemi.Ciz(spriteBatch, gemiTexture);
        gemi.StaminaCiz(spriteBatch, pixel);
        asteroidManager.Ciz(spriteBatch, meteorTexture);
        mermiManager.Ciz(spriteBatch, pixel);

        spriteBatch.End();

        if (oyunBitti)
            Window.Title = "GAME OVER! Skor: " + skor + " | En Yuksek: " + skorYoneticisi.EnYuksekSkor + " | R ile yeniden basla";
        else
            Window.Title = "Asteroid Kac! Skor: " + skor + " | En Yuksek: " + skorYoneticisi.EnYuksekSkor;

        base.Draw(gameTime);
    }
}