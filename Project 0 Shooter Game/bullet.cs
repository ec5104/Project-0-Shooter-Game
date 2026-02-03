using System;
using Intro_to_Programming_for_Games;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Bullet : Entity
{
	private int _moveDir;
    public Bullet(Vector2 position, Texture2D texture, Game1 main, int moveDir) : base(position,texture, main)
	{
		_moveDir = moveDir;
	}

	public override void Update()
	{
		_position.Y -= 20 * _moveDir;
		
		foreach(var obj in _main._entityList)	
		{
			if (obj is Enemy enemy)
			{
				if (_rect.Intersects(obj.GetRect())&&(_moveDir == 1))
				{
					_main._entityList.Remove(obj);
                    _main._entityList.Add(new Enemy(new Vector2(_main._r.Next(0, 1920), 100), _main.Content.Load<Texture2D>("alien1"), _main));
                    _main._entityList.Add(new Enemy2(new Vector2(_main._r.Next(0, 1920), 100), _main.Content.Load<Texture2D>("alien2"), _main));
                    _main._entityList.Remove(this);
                    break;
				}
			}
		}

		if (_moveDir == -1)
		{
			if (_rect.Intersects(_main._player.GetRect()) && _main._hitCounter == 60)
			{
				_main._hit = true;
				_main._hitCounter = 0;
				_main._entityList.Remove(this);
			}
		}

		base.Update();


	}

}
