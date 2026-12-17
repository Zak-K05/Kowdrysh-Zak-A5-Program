// Include code libraries you need below (use the namespace).
using System;
using System.Numerics;

// The namespace your code is in.
namespace Game10003
{
    public class Game
    {
        // Player
        Vector2 playerPosition = new Vector2(200, 380);
        Vector2 playerVelocity = new Vector2(0, 0);
        int playerSize = 50;
        float playerGravity = 0.35f;
        float playerJumpSpeed = 10f;

        //
        int groundY = 400;

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.TargetFPS = 60;
        }

        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);
            DrawGround();
            HandlePlayer();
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

        void DrawGround()
        {
            Draw.LineSize = 0;
            Draw.FillColor = new Color(150, 75, 0);
            Draw.Rectangle(0, groundY, 800, 200);
        }
    }
}
