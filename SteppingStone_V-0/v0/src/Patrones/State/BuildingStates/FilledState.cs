/*
 * Estado lleno: Cuando un edificio tiene sus [contents] rellenos por completo
 * Si el edificio tiene una acción disponible => InActionState
 * Si no tiene una acción disponible y se vacía => EmptyState
*/

using v0.src.Buildings;

namespace v0.src.Patrones.State.BuildingStates;

public class FilledState : ABuildingState
{
    public FilledState(ABuilding building) : base(building)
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
