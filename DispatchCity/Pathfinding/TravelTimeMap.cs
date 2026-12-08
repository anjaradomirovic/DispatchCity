using DispatchCity.Core;

namespace DispatchCity.Pathfinding;

// vreme voznje od bolnice do svakog cvora
// dijkstra kroz ceo graf
// toplotna mapa
public class TravelTimeMap
{
    private readonly CityGraph _graph;
    private readonly Node _source;
    private readonly float[] _times;   //beskonacno ako se ne stize, ide po id-ju

    // najduze vreme do nekog cvora, toplotna mapa
    public float MaxTime { get; private set; }

    public TravelTimeMap(CityGraph graph, Node source)
    {
        _graph = graph;
        _source = source;
        _times = new float[graph.Nodes.Count];
        Recompute();
    }

    public float TimeTo(Node node)
    {
        return _times[node.Id];
    }

    public void Recompute()
    {
        Array.Fill(_times, float.PositiveInfinity);
        _times[_source.Id] = 0f;

        var open = new PriorityQueue<Node, float>();
        open.Enqueue(_source, 0f);

        while (open.TryDequeue(out Node? current, out float time))
        {
            //nadjen bolji put , preskoci
            if (time > _times[current.Id])
            {
                continue;
            }

            foreach (Edge edge in current.Outgoing)
            {
                float cost = edge.TravelTime;
                if (float.IsPositiveInfinity(cost))
                {
                    continue;   // zatvorena ulica
                }

                float newTime = time + cost;
                if (newTime < _times[edge.To.Id])
                {
                    _times[edge.To.Id] = newTime;
                    open.Enqueue(edge.To, newTime);
                }
            }
        }

        MaxTime = 0f;
        foreach (float time in _times)
        {
            if (!float.IsPositiveInfinity(time) && time > MaxTime)
            {
                MaxTime = time;
            }
        }
    }
}