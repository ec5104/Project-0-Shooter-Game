using System;
using Intro_to_Programming_for_Games;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;



public class Enemy2: Enemy
{
    private int shootCounter;

    public Enemy2(Vector2 position, Texture2D texture, Game1 main) : base(position, texture, main)
    {
        shootCounter = 0;
    }

    public override void Update()
    {
        if (shootCounter == 120)
        {
            _canShoot = true;
            shootCounter = 0;

        }
        shootCounter++;
        base.Update();
    }
}
