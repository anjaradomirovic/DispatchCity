using System.Numerics;

namespace DispatchCity.Rendering;

// jedna instanca kruga
public readonly record struct CircleInstance(Vector2 Position, float Radius, Vector3 Color);