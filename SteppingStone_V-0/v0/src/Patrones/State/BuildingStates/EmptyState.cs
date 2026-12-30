/*
 * Estado vacio: Cuando un edificio no tiene nada en [contents]
 * Cuando se llena algo ->
 *  Si solo tiene 1 slot => FilledState
 *  Si tiene más de 1 slot => Half_FilledState
*/

using v0.src.Buildings;

namespace v0.src.Patrones.State.BuildingStates;

public class EmptyState : ABuildingState
{
    public EmptyState(ABuilding building) : base(building)
    {
    }

    public override void Enter()
    {
        throw new NotImplementedException();
    }

    public override void Exit()
    {
        throw new NotImplementedException();
    }

    public override void Update(float deltaTime)
    {
        throw new NotImplementedException();
    }
}
