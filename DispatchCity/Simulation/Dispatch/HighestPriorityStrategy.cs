using DispatchCity.Pathfinding;

namespace DispatchCity.Simulation.Dispatch;

// najvisi prioritet provo, ako su jednaki nize zdravlje
public class HighestPriorityStrategy : OrderedDispatchStrategy
{
    public HighestPriorityStrategy(IPathfinder pathfinder) : base(pathfinder)
    {
    }

    public override string Name
    {
        get { return "Najvisi prioritet"; }
    }

    protected override IEnumerable<EmergencyCall> Order(IReadOnlyList<EmergencyCall> waiting)
    {
        // Priority je enum (Low < Medium < High), pa opadajuce znaci najhitniji prvi.
        return waiting
            .OrderByDescending(call => call.Priority)
            .ThenBy(call => call.Patient.Health);
    }
}