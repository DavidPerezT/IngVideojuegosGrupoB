using System.Numerics;
using Raylib_cs;

namespace v0;

/*
 * Gameloop básico
*/

public class FixedGameLoop
{
    private const int FPS = 60;
    private const int SCREEN_WIDTH = 1080;
    private const int SCREEN_HEIGHT = 720;
    
    public void Run()
    {
        Init();
        
        double fixedUpdateInterval = 1 / 60d;
        double lastTime = Raylib.GetTime();
        double lag = 0;
        
        while (!Raylib.WindowShouldClose())
        {
            double currentTime = Raylib.GetTime();
            float deltaTime = (float)(currentTime - lastTime);
            lastTime = currentTime;
            lag += deltaTime;
            
            ReadInput();
            Update(deltaTime);

            while (lag >= fixedUpdateInterval)
            {
                FixedUpdate((float)fixedUpdateInterval);    
                lag -= fixedUpdateInterval;
            }
            
            Render();
        }

        Raylib.CloseWindow();
    }

    private void Init()
    {

        Raylib.InitWindow(
            SCREEN_WIDTH,
            SCREEN_HEIGHT,
            "Test");

        //Raylib.ToggleBorderlessWindowed();

        Raylib.SetTargetFPS(FPS);
    }

    private void ReadInput()
    {
        // Read input
    }

    private void Update(float deltaTime)
    {
        // Update game logic
    }

    private void FixedUpdate(float fixedDeltaTime)
    {
        //player.Update(fixedDeltaTime);
    }

    private void Render()
    {
        // Render
        Raylib.BeginDrawing();
            
        // Render: clean background
        Raylib.ClearBackground(Color.Black);

        RenderFpsCounter();
            
        Raylib.EndDrawing();
    }
    
    private void RenderFpsCounter()
    {
        const int fpsFontSize = 20;
        const int fpsMargin = 10;

        string fpsText = $"FPS: {Raylib.GetFPS()}";
        int textWidth = Raylib.MeasureText(fpsText, fpsFontSize);
        
        int x = Raylib.GetScreenWidth() - textWidth - fpsMargin;
        int y = SCREEN_HEIGHT - 30;
        Raylib.DrawText(fpsText, x, y, fpsFontSize, Color.Green);
    }
}