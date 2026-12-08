using DispatchCity.Core;
using DispatchCity.Pathfinding;

namespace DispatchCity.Simulation.Dispatch;

public abstract class OrderedDispatchStrategy : IDispatchStrategy
{
    private readonly IPathfinder _pathfinder;

    protected OrderedDispatchStrategy(IPathfinder pathfinder)
    {
        _pathfinder = pathfinder;
    }

    public abstract string Name { get; }
    //redosled
    protected abstract IEnumerable<EmergencyCall> Order(IReadOnlyList<EmergencyCall> waiting);

    public IReadOnlyList<AssignAmbulanceCommand> Decide(GameWorld world)
    {
        var commands = new List<AssignAmbulanceCommand>();
        var used = new HashSet<Ambulance>();

        var waiting = new List<EmergencyCall>();
        foreach (EmergencyCall call in world.Calls)
        {
            if (call.Status == CallStatus.Waiting)
            {
                waiting.Add(call);
            }
        }

        foreach (EmergencyCall call in Order(waiting))
        {
            Ambulance? best = null;
            float bestTime = float.PositiveInfinity;

            foreach (Ambulance ambulance in world.Ambulances)
            {
                if (!ambulance.IsAvailable || used.Contains(ambulance))
                {
                    continue;
                }

                float time = TravelTime(ambulance.CurrentNode, call.Location);
                if (time < bestTime)
                {
                    bestTime = time;
                    best = ambulance;
                }
            }

            if (best != null)
            {
                used.Add(best);
                commands.Add(new AssignAmbulanceCommand(best, call));
            }
        }
        return commands;
    }

    private float TravelTime(Node from, Node to)
    {
        IReadOnlyList<Edge>? path = _pathfinder.FindPath(from, to);
        if (path == null)
        {
            return float.PositiveInfinity;
        }

        float total = 0f;
        foreach (Edge edge in path)
        {
            total += edge.TravelTime;
        }
        return total;
    }
}