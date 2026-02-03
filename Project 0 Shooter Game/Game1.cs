using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;

namespace Intro_to_Programming_for_Games;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _entityBatch;

    public Entity _player;
    private Manager _manager;

    public List<Entity> _entityList;
    private Texture2D _bulletTexture;
    private int shootCounter;
    public Random _r;

    public bool _hit;
    public int _hitCounter;


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.PreferredBackBufferHeight = 1080;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        //_shipPos = new Vector2(100, 900);
        _player = new Entity(new Vector2(100, 900), Content.Load<Texture2D>("ship"), this);
        _manager = new Manager();

        _entityList = new List<Entity>();

        shootCounter = 60;
        _hitCounter = 60;

        _hit = false;

        _r = new Random();


        for (int i = 0; i < 1; i++)
        {
            _entityList.Add(new Enemy2(new Vector2(_r.Next(0, 1920), 100), Content.Load<Texture2D>("alien2"), this));
        }
        for (int i = 0; i < 4; i++)
        {
            _entityList.Add(new Enemy(new Vector2(1920 / 5 * i, 100), Content.Load<Texture2D>("alien1"), this));
        }



        base.Initialize();
    }

    protected override void LoadContent()
    {
        _entityBatch = new SpriteBatch(GraphicsDevice);
        _bulletTexture = Content.Load<Texture2D>("bullet");

        // TODO: use this.Content to load your game content here
        //_ship = Content.Load<Texture2D>("ship");
    }

    protected override void Update(GameTime gameTime)
    {
        if (shootCounter < 60) shootCounter++;
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        //directional controls
        if (Keyboard.GetState().IsKeyDown(Keys.D)) _player.Translate(new Vector2(10, 0));
        if (Keyboard.GetState().IsKeyDown(Keys.A)) _player.Translate(new Vector2(-10, 0));
        if (Keyboard.GetState().IsKeyDown(Keys.W)) _player.Translate(new Vector2(0, -10));
        if (Keyboard.GetState().IsKeyDown(Keys.S)) _player.Translate(new Vector2(0, 10));

        //shoot controls
        if (Keyboard.GetState().IsKeyDown(Keys.Space) && shootCounter == 60)
        {
            _entityList.Add(new Bullet(_player.Position, _bulletTexture,this, 1));
            shootCounter = 0;
        }

        // Iterate over a snapshot to avoid modifying the collection while enumerating
        foreach (Entity entity in _entityList.ToArray())
        {
            entity.Update();
            if (entity._canShoot)
            {
                _entityList.Add(new Bullet(entity.getPos(), _bulletTexture, this, -1));
                entity._canShoot = false;
            }
        }

        if (_hitCounter < 60)
        {
            _hitCounter++;
        }
        else
        {
            _hit = false;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here
        _entityBatch.Begin();

        //_entities.Draw(_ship, _shipPos, null, Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None,0f);
        if(!_hit) _player.Draw(_entityBatch);

        for(int i = 0; i < _entityList.Count; i++)
        {
            _entityList[i].Draw(_entityBatch);
        }

        _entityBatch.End();


        base.Draw(gameTime);
    }
}
