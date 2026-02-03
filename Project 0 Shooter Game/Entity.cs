using System;
using Intro_to_Programming_for_Games;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Entity
{
	protected Texture2D _texture;
	protected Vector2 _position;
	protected Rectangle _rect;
	public bool _canShoot;
	public Game1 _main;

    public Vector2 Position => _position;

	public Entity(Vector2 position, Texture2D texture, Game1 main)
	{
		_position = position;
		_texture = texture;
        _rect = new Rectangle((int)_position.X, (int)_position.Y, _texture.Width, _texture.Height);
		_canShoot = false;
		_main = main;

    }

	public Rectangle GetRect()
	{
		return _rect;
    }

    public virtual void Update()
	{
        _rect = new Rectangle((int)_position.X, (int)_position.Y, 50, 50);

    }

	public virtual void Draw(SpriteBatch spritebatch)
	{
		spritebatch.Draw(_texture, _position, null, Color.White, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
		
		
	}

	public void Translate(Vector2 translation)
	{
		_position.X += translation.X;
		_position.Y += translation.Y;
	}

	public virtual bool nextPos()
	{
		return true;
	}

	public virtual void changeDir()
	{

	}

	public Vector2 getPos()
	{
		return _position;
	}

}

