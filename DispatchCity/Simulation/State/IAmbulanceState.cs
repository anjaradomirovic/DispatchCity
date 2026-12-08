using DispatchCity.Simulation;

namespace DispatchCity.Simulation.State;

public interface IAmbulanceState
{
    string Name { get; }

    void Enter(Ambulance ambulance);
    // za svaki frejm dok je u stanju
    void Update(Ambulance ambulance, float deltaSeconds);
}