using System;
using Intro_to_Programming_for_Games;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;



public class Enemy : Entity
{

    //private int frameCounter;
    //private int moveDuration;
    private float nextPositionX;

    private float moveSpeed;
    private Vector2 moveDirection;
    

    public Enemy(Vector2 position, Texture2D texture, Game1 main) : base(position, texture, main)
    {
        //frameCounter = 0;
        //moveDuration = 60 * 3;

        moveSpeed = 5;
        moveDirection = new Vector2(1, 0);
        nextPositionX = 0;
    }
    
    public override void Update()
    {
        if(nextPos())
        {
            changeDir();
            _position.Y += 100;
        }
        _position.X += moveSpeed * moveDirection.X;


        //frameCounter++
        //if (frameCounter > moveDuration)
        //{
        //    moveDirection.X *= -1;
        //    frameCounter = 0;
        //}

    }

    public override bool nextPos()
    {
        nextPositionX = _position.X + (moveSpeed * moveDirection.X);
        if ((nextPositionX + (_texture.Width / 2) > 1920) || (nextPositionX < 0))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public override void changeDir()
    {
        moveDirection.X = -moveDirection.X;

    }

}