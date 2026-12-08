using System.Numerics;
using DispatchCity.Config;
using DispatchCity.Core;

namespace DispatchCity.Simulation;

// CPU - guzva
// najjaca u centru, linearno opada ka ivicama i nestaje polako,
// kruznog oblika, random sve
// smanjuje brzinu ulici, A* menja kada se guzva menja

public class TrafficModel
{
    private class Jam
    {
        public Vector2 Center;
        public float Radius;
        public float Strength;     // 0-1
        public float Remaining;    // vreme do nestajanja
    }

    private readonly GameConfig _config;
    private readonly CityGraph _graph;
    private readonly Random _random;
    private readonly List<Jam> _jams = new List<Jam>();
    private float _timeToNextJam;

    public TrafficModel(GameConfig config, CityGraph graph)
    {
        _config = config;
        _graph = graph;
        _random = new Random(config.Seed + 6);
        _timeToNextJam = config.FirstJamDelaySeconds;
    }

    public void Update(float deltaSeconds)
    {
        if (!_config.JamsEnabled)
        {
            return;
        }

        _timeToNextJam -= deltaSeconds;
        if (_timeToNextJam <= 0f && _jams.Count < _config.MaxActiveJams)
        {
            StartJam();
            _timeToNextJam = _config.JamIntervalSeconds * (0.5f + (float)_random.NextDouble());
        }

        for (int i = _jams.Count - 1; i >= 0; i--)
        {
            _jams[i].Remaining -= deltaSeconds;
            if (_jams[i].Remaining <= 0f)
            {
                _jams.RemoveAt(i);
            }
        }


        float ease = Math.Min(1f, deltaSeconds / _config.CongestionEaseSeconds);
        foreach (Edge edge in _graph.Edges)
        {
            float target = TargetFor(edge);
            edge.Congestion += (target - edge.Congestion) * ease;

            if (edge.Congestion < 0.005f && target == 0f)
            {
                edge.Congestion = 0f;
            }
        }
    }

    private void StartJam()
    {
        WorldMetrics metrics = _config.Metrics;
        Node center = _graph.Nodes[_random.Next(_graph.Nodes.Count)];

        float radius = metrics.JamRadiusMin
                       + (float)_random.NextDouble() * (metrics.JamRadiusMax - metrics.JamRadiusMin);

        _jams.Add(new Jam
        {
            Center = center.Position,
            Radius = radius,
            Strength = 0.6f + 0.4f * (float)_random.NextDouble(),
            Remaining = _config.JamDurationSeconds,
        });
    }

    // racuna se po centru ulice -> jednaka u oba smera
    private float TargetFor(Edge edge)
    {
        Vector2 middle = (edge.From.Position + edge.To.Position) / 2f;
        float target = 0f;

        foreach (Jam jam in _jams)
        {
            float distance = Vector2.Distance(middle, jam.Center);
            float falloff = 1f - distance / jam.Radius;
            if (falloff > 0f)
            {
                target = Math.Max(target, jam.Strength * falloff);
            }
        }
        return target;
    }
}