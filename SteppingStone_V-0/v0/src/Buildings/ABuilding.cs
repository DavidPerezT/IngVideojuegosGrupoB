using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using v0.src.Elements;

namespace v0.src.Buildings;

/*
 * Edificio genérico
 * Base del prototipo edificio
*/

public abstract class ABuilding : IGameObject
{
    public Vector2 position;
    public List<AElement> contents;
    protected abstract Raylib_cs.Rectangle Sprite { get; set; }

    public ABuilding(Vector2 position)
    {
        this.position = position;
        // Los sprites no se como ponerlos alv :V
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
    public void Destroy()
    {
        throw new NotImplementedException();
    }
}
