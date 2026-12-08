using System.Numerics;

namespace DispatchCity.Core;

public class CityGraph
{
    private readonly List<Node> _nodes = new();
    private readonly List<Edge> _edges = new();

    public IReadOnlyList<Node> Nodes => _nodes;
    public IReadOnlyList<Edge> Edges => _edges;

    public Node AddNode(Vector2 position)
    {
        var node = new Node(_nodes.Count, position);
        _nodes.Add(node);
        return node;
    }

    public Edge AddEdge(Node from, Node to, RoadType type, float speedLimit)
    {
        var edge = new Edge(from, to, type, speedLimit);
        from.Outgoing.Add(edge);
        _edges.Add(edge);
        return edge;
    }

    // najveca brzina u gradu
    public float MaxSpeed()
    {
        float max = 0f;
        foreach (Edge edge in _edges)
        {
            if (edge.SpeedLimit > max)
            {
                max = edge.SpeedLimit;
            }
        }
        return max;
    }

    // vraca granu od - do, ako postoji
    public Edge? FindEdge(Node from, Node to)
    {
        foreach (Edge edge in from.Outgoing)
        {
            if (edge.To == to)
            {
                return edge;
            }
        }
        return null;
    }

    // skida granu
    public void RemoveEdge(Edge edge)
    {
        edge.From.Outgoing.Remove(edge);
        _edges.Remove(edge);
    }

    // vraca
    public void RestoreEdge(Edge edge)
    {
        edge.From.Outgoing.Add(edge);
        _edges.Add(edge);
    }

    // dvosmerna ulica = dve usmerene grane
    public void AddTwoWay(Node a, Node b, RoadType type, float speedLimit)
    {
        AddEdge(a, b, type, speedLimit);
        AddEdge(b, a, type, speedLimit);
    }
}