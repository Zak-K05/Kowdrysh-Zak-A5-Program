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
        // Player
        float score = 0f;

        Vector2 playerPosition = new Vector2(200, 380);
        Vector2 playerVelocity = new Vector2(0, 0);
        int playerSize = 50;
        float playerGravity = 0.35f;
        float playerJumpSpeed = 10f;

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
            ResetGame();
        }

        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);
            DrawGround();
            HandleSpikeEnable();
            HandleSpikes();
            HandlePlayer();
            HandleScore();
        }

        void HandleScore()
        {
            score += Time.DeltaTime;
            Text.Draw($"Score: {(int)score}", 0, 0);
        }

        void ResetGame() 
        {
            ResetSpikes();
            
            score = 0f;
            playerPosition = new Vector2(200, 380);
            playerVelocity = new Vector2(0, 0);
        }

        void HandlePlayer()
        {
            // Apply gravity once per frame
            playerVelocity = new Vector2(playerVelocity.X, playerVelocity.Y + playerGravity);

            // Move player by its velocity
            playerPosition = playerPosition + playerVelocity;

            // Landing on ground
            if (playerPosition.Y + playerSize >= groundY)
            {
                playerPosition = new Vector2(playerPosition.X, groundY - playerSize);
                playerVelocity = new Vector2(playerVelocity.X, 0);
                HandleJump();
            }

            // Draw player at position
            Draw.FillColor = Color.Red;
            Draw.Rectangle(playerPosition, new Vector2(playerSize, playerSize));
        }

        void HandleJump()
        {
            // Space is down add jump speed to player velocity
            if (Input.IsKeyboardKeyDown(KeyboardInput.Space))
            {
                playerVelocity = new Vector2(playerVelocity.X, -playerJumpSpeed);
            }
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

                if (playerPosition.X + playerSize >= spikes[i].position.X && // Right side of player is past left side of spike
                   playerPosition.X <= spikes[i].position.X + spikes[i].position.X && // And left side of player is past right side of spike
                   playerPosition.Y + playerSize >= spikes[i].position.Y - spikes[i].spikeSize) // And bottom side of player is past top side of spike
                {
                    ResetGame();
                    break;
                }
            }
        }

        void ResetSpikes()
        {
            for (int i = 0; i < spikes.Length; i++)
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