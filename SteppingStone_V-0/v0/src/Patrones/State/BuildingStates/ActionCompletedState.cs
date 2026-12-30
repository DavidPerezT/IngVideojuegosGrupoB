/*
 * Estado acción completada: Cuando un efificio ha completado su acción (Y esta esperando a que se libere su output)
 * Cuando se libera el output => EmptyState
*/

using v0.src.Buildings;

namespace v0.src.Patrones.State.BuildingStates;

public class ActionCompletedState : ABuildingState
{
    public ActionCompletedState(ABuilding building) : base(building)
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
