/*
 * Interfaz para el patrón state
 * Define los metodos que ejecutar cuando se entra/sale de un estado
*/

namespace v0.src.Patrones.State;
public interface IState
{
    public void Enter();
    public void Exit();
    public void Update(float deltaTime);
}
