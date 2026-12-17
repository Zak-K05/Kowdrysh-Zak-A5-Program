// Include code libraries you need below (use the namespace).
using System;
using System.Data;
using System.Numerics;

// The namespace your code is in.
namespace Game10003
{
    public class Game
    {
        // Place your variables here:
        

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.TargetFPS = 60;
        }

        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);
            DrawGround();
            Spike testSpike = new Spike();
            testSpike.Update();
        }


        void DrawGround()
        {
            Draw.LineSize = 0;
            Draw.FillColor = new Color(150, 75, 0);
            Draw.Rectangle(0, 400, 800, 200);
        }
    }

    public class Spike
    {
        public Vector2 position = new Vector2(400, 300);//800, 400);
        int spikeSize = 30;

        public void Update()
        {
            Draw.FillColor = Color.Black;
            Draw.Triangle(position, position + new Vector2(spikeSize / 2, -spikeSize), position + new Vector2(spikeSize, 0));
        }

    }
}