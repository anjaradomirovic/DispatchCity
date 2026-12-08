using System.Numerics;
using DispatchCity.Config;
using DispatchCity.Core;
using DispatchCity.Pathfinding;
using DispatchCity.Simulation;
using OpenTK.Graphics.OpenGL4;

namespace DispatchCity.Rendering;

public class RoadLayer : IRenderLayer
{
    private const int CircleSegments = 10;
    private const int FloatsPerVertex = 7;   // x, y, r, g, b, raskrsnica, ulica

    private const float None = -1f;

    private readonly Shader _shader;
    private readonly ViewOptions _options;
    private WorldMetrics _metrics = null!;       // postavlja se u Initialize
    private int _vao;
    private int _vbo;
    private int _vertexCount;

    private int _heatTexture;
    private int _congestionTexture;
    private float[] _heatValues = Array.Empty<float>();
    private float[] _congestionValues = Array.Empty<float>();

    public RoadLayer(Shader shader, ViewOptions options)
    {
        _shader = shader;
        _options = options;
    }

    public void Initialize(GameWorld world)
    {
        CityGraph graph = world.Graph;
        _metrics = world.Config.Metrics;
        var data = new List<float>();
        var edgeIndex = new Dictionary<Edge, int>();
        for (int i = 0; i < graph.Edges.Count; i++)
        {
            edgeIndex[graph.Edges[i]] = i;
        }

        AddRoadsOfType(graph, RoadType.Local, edgeIndex, data, true);
        AddRoadsOfType(graph, RoadType.Main, edgeIndex, data, true);
        AddRoadsOfType(graph, RoadType.Avenue, edgeIndex, data, true);
        AddRoadsOfType(graph, RoadType.Local, edgeIndex, data, false);
        AddRoadsOfType(graph, RoadType.Main, edgeIndex, data, false);
        AddRoadsOfType(graph, RoadType.Avenue, edgeIndex, data, false);
        AddOneWayArrows(graph, data);

        float[] array = data.ToArray();
        _vertexCount = array.Length / FloatsPerVertex;

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, array.Length * sizeof(float), array, BufferUsageHint.StaticDraw);

        int stride = FloatsPerVertex * sizeof(float);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(2, 1, VertexAttribPointerType.Float, false, stride, 5 * sizeof(float));
        GL.EnableVertexAttribArray(2);
        GL.VertexAttribPointer(3, 1, VertexAttribPointerType.Float, false, stride, 6 * sizeof(float));
        GL.EnableVertexAttribArray(3);

        _heatValues = new float[graph.Nodes.Count];
        _congestionValues = new float[graph.Edges.Count];
        _heatTexture = CreateTexture(_heatValues.Length);
        _congestionTexture = CreateTexture(_congestionValues.Length);

        Update(world);
    }

    public void Update(GameWorld world)
    {
        CityGraph graph = world.Graph;

        TravelTimeMap times = world.TravelTimes;
        for (int i = 0; i < graph.Nodes.Count; i++)
        {
            _heatValues[i] = HeatOf(times, graph.Nodes[i]);
        }

        for (int i = 0; i < graph.Edges.Count; i++)
        {
            _congestionValues[i] = graph.Edges[i].Congestion;
        }

        Upload(_heatTexture, _heatValues);
        Upload(_congestionTexture, _congestionValues);
    }

    public void Render(Camera2D camera)
    {
        _shader.Use();
        _shader.SetMatrix("uViewProj", camera.ViewProjection);

        _shader.SetFloat("uHeatMode", _options.ShowHeatMap ? 1f : 0f);
        _shader.SetFloat("uTrafficMode", _options.ShowTraffic ? 1f : 0f);
        _shader.SetVector3("uNear", Palette.HeatNear);
        _shader.SetVector3("uMid", Palette.HeatMid);
        _shader.SetVector3("uFar", Palette.HeatFar);
        _shader.SetVector3("uJamMid", Palette.JamMid);
        _shader.SetVector3("uJamHigh", Palette.JamHigh);

        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture1D, _heatTexture);
        GL.ActiveTexture(TextureUnit.Texture1);
        GL.BindTexture(TextureTarget.Texture1D, _congestionTexture);
        _shader.SetInt("uHeatTex", 0);
        _shader.SetInt("uCongestionTex", 1);

        GL.BindVertexArray(_vao);
        GL.DrawArrays(PrimitiveType.Triangles, 0, _vertexCount);

        GL.ActiveTexture(TextureUnit.Texture0);
    }

    public void Dispose()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        GL.DeleteTexture(_heatTexture);
        GL.DeleteTexture(_congestionTexture);
    }

    private static int CreateTexture(int size)
    {
        int texture = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture1D, texture);
        GL.TexImage1D(TextureTarget.Texture1D, 0, PixelInternalFormat.R32f, size, 0,
            PixelFormat.Red, PixelType.Float, IntPtr.Zero);

        GL.TexParameter(TextureTarget.Texture1D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture1D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture1D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
        return texture;
    }

    private static void Upload(int texture, float[] values)
    {
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture1D, texture);
        GL.TexSubImage1D(TextureTarget.Texture1D, 0, 0, values.Length,
            PixelFormat.Red, PixelType.Float, values);
    }

    private float WidthOf(RoadType type)
    {
        return _metrics.RoadWidth(type);
    }

    private static float HeatOf(TravelTimeMap times, Node node)
    {
        float max = times.MaxTime;
        float time = times.TimeTo(node);
        if (max <= 0f || float.IsPositiveInfinity(time))
        {
            return 1f;
        }
        return time / max;
    }

    private void AddRoadsOfType(CityGraph graph, RoadType type, Dictionary<Edge, int> edgeIndex, List<float> data, bool border)
    {
        Vector3 color = border ? Palette.RoadBorder : Palette.RoadColor(type);
        float width = WidthOf(type) + (border ? 2f * _metrics.RoadBorder : 0f);

        foreach (Edge edge in graph.Edges)
        {
            if (edge.Type != type)
            {
                continue;
            }

            bool oneWay = graph.FindEdge(edge.To, edge.From) == null;
            if (!oneWay && edge.From.Id > edge.To.Id)
            {
                continue;
            }

            float index = border ? None : edgeIndex[edge];

            AddQuad(edge, width, color, index, border, data);
            AddCircle(edge.From, width / 2f, color, index, border, data);
            AddCircle(edge.To, width / 2f, color, index, border, data);
        }
    }

    // jednosmerna, trougao na centru u smeru voznje
    private void AddOneWayArrows(CityGraph graph, List<float> data)
    {
        Vector3 color = Palette.OneWayArrow;

        foreach (Edge edge in graph.Edges)
        {
            if (graph.FindEdge(edge.To, edge.From) != null)
            {
                continue;   // dvosmerna
            }

            float size = WidthOf(edge.Type) * 0.45f;
            Vector2 direction = Vector2.Normalize(edge.To.Position - edge.From.Position);
            Vector2 normal = new Vector2(-direction.Y, direction.X);
            Vector2 middle = (edge.From.Position + edge.To.Position) / 2f;

            AddVertex(middle + direction * size, color, None, None, data);
            AddVertex(middle - direction * size * 0.6f + normal * size * 0.7f, color, None, None, data);
            AddVertex(middle - direction * size * 0.6f - normal * size * 0.7f, color, None, None, data);
        }
    }

    
    private void AddQuad(Edge edge, float width, Vector3 color, float edgeIndex, bool border, List<float> data)
    {
        Vector2 from = edge.From.Position;
        Vector2 to = edge.To.Position;
        Vector2 direction = Vector2.Normalize(to - from);
        Vector2 normal = new Vector2(-direction.Y, direction.X) * (width / 2f);

        Vector2 a = from + normal;
        Vector2 b = from - normal;
        Vector2 c = to - normal;
        Vector2 d = to + normal;

        float nodeFrom = border ? None : edge.From.Id;
        float nodeTo = border ? None : edge.To.Id;

        AddVertex(a, color, nodeFrom, edgeIndex, data);
        AddVertex(b, color, nodeFrom, edgeIndex, data);
        AddVertex(c, color, nodeTo, edgeIndex, data);

        AddVertex(a, color, nodeFrom, edgeIndex, data);
        AddVertex(c, color, nodeTo, edgeIndex, data);
        AddVertex(d, color, nodeTo, edgeIndex, data);
    }

    private void AddCircle(Node node, float radius, Vector3 color, float edgeIndex, bool border, List<float> data)
    {
        Vector2 center = node.Position;
        float nodeIndex = border ? None : node.Id;

        for (int i = 0; i < CircleSegments; i++)
        {
            float angle1 = (float)(i * 2.0 * Math.PI / CircleSegments);
            float angle2 = (float)((i + 1) * 2.0 * Math.PI / CircleSegments);

            Vector2 p1 = center + new Vector2(MathF.Cos(angle1), MathF.Sin(angle1)) * radius;
            Vector2 p2 = center + new Vector2(MathF.Cos(angle2), MathF.Sin(angle2)) * radius;

            AddVertex(center, color, nodeIndex, edgeIndex, data);
            AddVertex(p1, color, nodeIndex, edgeIndex, data);
            AddVertex(p2, color, nodeIndex, edgeIndex, data);
        }
    }

    private void AddVertex(Vector2 position, Vector3 color, float node, float edge, List<float> data)
    {
        data.Add(position.X);
        data.Add(position.Y);
        data.Add(color.X);
        data.Add(color.Y);
        data.Add(color.Z);
        data.Add(node);
        data.Add(edge);
    }
}