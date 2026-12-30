/*
 * Clase base de los estados de un edificio
*/

using v0.src.Buildings;

namespace v0.src.Patrones.State.BuildingStates;

public abstract class ABuildingState : IState
{
    protected ABuilding Building { get; }

    protected ABuildingState(ABuilding building)
    {
        Building = building;
    }

    public abstract void Enter();
    public abstract void Exit();
    public abstract void Update(float deltaTime);
}
