// Include code libraries you need below (use the namespace).
using System;
using System.Data;
using System.Numerics;

// The namespace your code is in.
namespace Game10003
{
    public class Game
    {
        // Ground 
        const int groundY = 400;

        // Spikes
        float spikeSpeed = 5f;
        Vector2 spikeStartPositon = new Vector2(800, groundY);
        Spike[] spikes = new Spike[10];

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.TargetFPS = 60;
            ResetSpikes();
            spikes[1].active = true;
        }

        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);
            DrawGround();
            HandleSpikes();
        }

        void HandleSpikes()
        {
            for (int i = 0; i < spikes.Length; i++)
            {
                // Spike isnt active
                if (!spikes[i].active) 
                {
                    spikes[i].position = new Vector2(800, groundY);
                    continue; 
                }
                
                // Spike is off screen
                if (spikes[i].position.X + spikes[i].spikeSize < 0)
                {
                    DisableSpike(i);
                    continue;
                }

                spikes[i].position = new Vector2(spikes[i].position.X - spikeSpeed, spikes[i].position.Y);
                spikes[i].DrawSpike();
            }
        }

        void DisableSpike(int index)
        {
            spikes[index].active = false;
        }

        void ResetSpikes()
        {
            for (int i = 0;i < spikes.Length;i++)
            {
                spikes[i] = new Spike(spikeStartPositon);
            }
        }

        void DrawGround()
        {
            Draw.LineSize = 0;
            Draw.FillColor = new Color(150, 75, 0);
            Draw.Rectangle(0, groundY, 800, 200);
        }
    }

    public class Spike
    {
        public Vector2 position;
        public int spikeSize = 30;
        public bool active = false;

        public Spike(Vector2 position) { this.position = position; }

        public void DrawSpike()
        {
            Draw.FillColor = Color.Black;
            Draw.Triangle(position, position + new Vector2(spikeSize / 2, -spikeSize), position + new Vector2(spikeSize, 0));
        }

    }
}