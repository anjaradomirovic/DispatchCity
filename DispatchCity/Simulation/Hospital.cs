using DispatchCity.Core;

namespace DispatchCity.Simulation;

public class Hospital
{
    public string Name { get; }
    public Node Node { get; }
    public Hospital(string name, Node node)
    {
        Name = name;
        Node = node;
    }
}