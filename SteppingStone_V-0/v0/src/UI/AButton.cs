using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace v0.src.UI;

/*
 * - Press the jenson.
 * - Ok but what does it do?
 * - It blows up Norris.
*/

public abstract class AButton : IGameObject
{
    public int x;
    public int y;
    public int width;
    public int height;

    public AButton(int x, int y, int width, int height)
    {
        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
    }

    private void pressed()
    {
        Console.WriteLine("The button has been pressed");
        throw new NotImplementedException();
    }

    public void CheckIfPressed(Vector2 posPressed)
    {
        throw new NotImplementedException();
    }

    public void Destroy()
    {
        throw new NotImplementedException();
    }

    public void FixedUpdate(float fixedDeltaTime)
    {
        throw new NotImplementedException();
    }

    public void Initialize()
    {
        throw new NotImplementedException();
    }

    public void Input()
    {
        throw new NotImplementedException();
    }

    public void Render()
    {
        throw new NotImplementedException();
    }

    public void Update(float deltaTime)
    {
        throw new NotImplementedException();
    }
}
