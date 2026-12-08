using DispatchCity.Simulation.State;

namespace DispatchCity.Simulation.States;

//  bez pacijenta lak slucaj/smrt
public class ReturningState : IAmbulanceState
{
    private bool _driving;

    public string Name
    {
        get { return "Returning"; }
    }

    public void Enter(Ambulance ambulance)
    {
        _driving = ambulance.DriveTo(ambulance.Hospital.Node);
    }

    public void Update(Ambulance ambulance, float deltaSeconds)
    {
        if (!_driving)
        {
            _driving = ambulance.DriveTo(ambulance.Hospital.Node);
            return;
        }

        if (ambulance.HasArrived)
        {
            ambulance.ChangeState(new IdleState());
        }
    }
}