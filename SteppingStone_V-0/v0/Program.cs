namespace GameLoop;

using GameLoopImp = FixedGameLoop;

class Program
{
    static void Main(string[] args)
    {
        GameLoopImp game = new GameLoopImp();
        game.Run();
    }
}
