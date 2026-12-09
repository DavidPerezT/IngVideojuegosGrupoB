using System.Numerics;
using Raylib_cs;

namespace GameLoop;

public class GameLoop
{
    private const int FPS = 30;
    
    private int _mazeScreenWidth;
    private int _mazeScreenHeight;
    
    
    public void Run()
    {
        Init();
        
        double lastTime = Raylib.GetTime();
        
        while (!Raylib.WindowShouldClose())
        {
            double currentTime = Raylib.GetTime();
            float deltaTime = (float)(currentTime - lastTime);
            lastTime = currentTime;
            
            ReadInput();
            Update(deltaTime);
            Render();
        }

        Raylib.CloseWindow();
    }

    private void Init()
    {
        Raylib.InitWindow(
            _mazeScreenWidth - 1, 
            _mazeScreenHeight + 48, 
            "Gameloop");
        
        Raylib.SetTargetFPS(FPS);
    }

    private void ReadInput()
    {
        // Read input
    }

    private void Update(float deltaTime)
    {
        // Update game logic
        //player.Update(deltaTime);
    }

    private void Render()
    {
        // Render
        Raylib.BeginDrawing();
            
        // Rener: clean background
        Raylib.ClearBackground(Color.Black);
           

        // Render: Title and FPS
        Raylib.DrawText("Hello NoGameloop!", 16, _mazeScreenHeight + 12, 20, Color.Yellow);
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
        int y = _mazeScreenHeight + 12;
        Raylib.DrawText(fpsText, x, y, fpsFontSize, Color.Green);
    }
}
