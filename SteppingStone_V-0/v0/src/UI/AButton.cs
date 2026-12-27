using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace v0.src.UI;

/*
 * - Press the jenson.
 * - Ok but what does it do?
 * - It blows up Norris.
*/

public abstract class AButton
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

    public void actionWhenPressed()
    {
        Console.WriteLine("The button has been pressed");
    }

}
