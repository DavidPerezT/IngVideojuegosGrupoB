/*
 * Estado medio-lleno: Estado especial para edificios con más de 1 input disponible
 * Cuando se llena por completo => FilledState
*/
using v0.src.Buildings;

namespace v0.src.Patrones.State.BuildingStates;

public class Half_FilledState : ABuildingState
{
    public Half_FilledState(ABuilding building) : base(building)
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
