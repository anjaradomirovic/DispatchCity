using DispatchCity.Core;

namespace DispatchCity.Pathfinding;

public interface IPathfinder
{
    string Name { get; }

    // null ako ne postoji, lista cvorova od starta do cilja
    IReadOnlyList<Edge>? FindPath(Node start, Node goal);
}