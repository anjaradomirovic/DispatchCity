namespace DispatchCity.Simulation.State;

public class IdleState : IAmbulanceState
{
    public string Name
    {
        get { return "Idle"; }
    }

    public void Enter(Ambulance ambulance)
    {
    }

    public void Update(Ambulance ambulance, float deltaSeconds)
    {
    }
}