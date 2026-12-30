/*
 * Interfaz del patrón observer (Observador)
*/

public interface IObserver<T>
{
    public void OnUpdate(T data);
}