using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using v0.src.Patrones;

namespace v0.src.Elements;

/*
 * Elemento genérico
 * Base del prototipo elemento
*/

public abstract class AElement : IGameObject, IPrototype<AElement>
{
    protected Vector2 position;
    protected abstract Raylib_cs.Rectangle Sprite { get; set; }
    //También añadir como atributo la lista de recetas

    public AElement(Vector2 position)
    {
        this.position = position;
        // Los sprites no se como ponerlos alv :V
    }

    protected AElement(AElement other)
    {
        this.position = other.position;
        // Igual con los sprites
    }

    public abstract AElement Clone();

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
    public void Destroy()
    {
        throw new NotImplementedException();
    }

}
