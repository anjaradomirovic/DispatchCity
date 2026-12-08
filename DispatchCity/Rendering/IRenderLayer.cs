using DispatchCity.Simulation;

namespace DispatchCity.Rendering;

public interface IRenderLayer : IDisposable
{
    void Initialize(GameWorld world);

    void Update(GameWorld world);

    void Render(Camera2D camera);
}