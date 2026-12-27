
namespace v0.src;

public interface IGameObject
{
    public void Initialize();
    public void Input();
    public void Update(float deltaTime);
    public void FixedUpdate(float fixedDeltaTime);
    public void Render();
    public void Destroy();
}
