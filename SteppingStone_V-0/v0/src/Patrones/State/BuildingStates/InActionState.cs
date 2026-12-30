/*
 * Estado en acción: Cuando un edificio esta haciendo su acción
 * Cuando termina la acción => ActionCompletedState
*/

using v0.src.Buildings;

namespace v0.src.Patrones.State.BuildingStates;

public class InActionState : ABuildingState
{
    public InActionState(ABuilding building) : base(building)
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
