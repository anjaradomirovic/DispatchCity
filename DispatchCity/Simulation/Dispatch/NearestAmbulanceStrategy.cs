using DispatchCity.Pathfinding;

namespace DispatchCity.Simulation.Dispatch;

public class NearestAmbulanceStrategy : OrderedDispatchStrategy
{
    public NearestAmbulanceStrategy(IPathfinder pathfinder) : base(pathfinder)
    {
    }

    public override string Name
    {
        get { return "Najblize vozilo"; }
    }

    protected override IEnumerable<EmergencyCall> Order(IReadOnlyList<EmergencyCall> waiting)
    {
        return waiting;
    }
}