using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace v0.src.UI;

/*
 * Define los elementos que ha de tener una interfaz
 * Se pinta a si misma en su update
 * Utiliza dirtyFlag para su actualización
*/

public abstract class AUI : IGameObject
{
    // Botones
    // Fondo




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
