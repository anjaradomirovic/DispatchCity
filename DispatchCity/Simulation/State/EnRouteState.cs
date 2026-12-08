using DispatchCity.Simulation.State;

namespace DispatchCity.Simulation.States;

// vozi ka cilju
public class EnRouteState : IAmbulanceState
{
    private bool _driving;

    public string Name
    {
        get { return "EnRoute"; }
    }

    public void Enter(Ambulance ambulance)
    {
        TryStart(ambulance);
    }

    public void Update(Ambulance ambulance, float deltaSeconds)
    {
        //cekamo na put
        if (!_driving)
        {
            TryStart(ambulance);
            return;
        }

        if (ambulance.HasArrived)
        {
            ambulance.ChangeState(new OnSceneState());
        }
    }

    private void TryStart(Ambulance ambulance)
    {
        if (ambulance.Call == null)
        {
            ambulance.ChangeState(new ReturningState());
            return;
        }
        _driving = ambulance.DriveTo(ambulance.Call.Location);
    }
}