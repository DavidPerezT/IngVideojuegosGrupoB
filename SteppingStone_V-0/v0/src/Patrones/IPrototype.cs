namespace v0.src.Patrones;

/*
 * Interfaz del patrón prototype
 * Utilizada para clonar elementos
*/

public interface IPrototype<T>
{
    public T Clone();
}
