// Include code libraries you need below (use the namespace).
using System;
using System.Numerics;

// The namespace your code is in.
namespace Game10003
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        // Player
        Vector2 playerPosition = new Vector2(260, 380);
        Vector2 playerVelocity = new Vector2(0, 0);
        int playerSize = 20;
        float playerGravity = 0.1f;
        float playerJumpSpeed = 5f;


        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.TargetFPS = 60;
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);
            DrawGround();
            HandlePlayer();
        }

        void HandlePlayer()
        {
            // Draw player at position
            Draw.FillColor = Color.Red;
            Draw.Rectangle(playerPosition, new Vector2(playerSize, playerSize));
        }

        void DrawGround()
        {
            Draw.LineSize = 0;
            Draw.FillColor = new Color(150, 75, 0);
            Draw.Rectangle(0, 400, 800, 200);
        }
    }
}
