// Include code libraries you need below (use the namespace).
using System;
using System.Data;
using System.Diagnostics;
using System.Numerics;

// The namespace your code is in.
namespace Game10003
{
    public class Game
    {
        // Ground 
        const int groundY = 400;

        // Spikes
        float minSpikeWaitTime = 1f;
        float maxSpikeWaitTime = 5f;
        float spikeWaitTime = 0f;

        float spikeSpeed = 5f;
        Vector2 spikeStartPositon = new Vector2(800, groundY);
        Spike[] spikes = new Spike[15];

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.TargetFPS = 60;
            ResetSpikes();
        }

        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);
            DrawGround();
            HandleSpikeEnable();
            Console.WriteLine(spikeWaitTime);
            HandleSpikes();
        }

        void HandleSpikeEnable()
        {
            if (spikeWaitTime <= 0f)
            {
                for (int i = 0; i < spikes.Length; i++)
                {
                    if (spikes[i].active == false)
                    {
                        spikes[i].active = true;
                        break;
                    }
                }
                
                spikeWaitTime = Random.Float(minSpikeWaitTime, maxSpikeWaitTime);
            }

            spikeWaitTime -= Time.DeltaTime;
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
                    spikes[i].active = false;
                    continue;
                }

                spikes[i].position = new Vector2(spikes[i].position.X - spikeSpeed, spikes[i].position.Y);
                spikes[i].DrawSpike();
            }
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