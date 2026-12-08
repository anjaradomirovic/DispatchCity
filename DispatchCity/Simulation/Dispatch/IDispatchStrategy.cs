namespace DispatchCity.Simulation.Dispatch;

// pravilo za odabir
public interface IDispatchStrategy
{
    string Name { get; }

    IReadOnlyList<AssignAmbulanceCommand> Decide(GameWorld world);
}