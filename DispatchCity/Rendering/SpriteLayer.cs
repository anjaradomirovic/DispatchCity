using System.Numerics;
using DispatchCity.Config;
using DispatchCity.Simulation;
using OpenTK.Graphics.OpenGL4;

namespace DispatchCity.Rendering;

public class SpriteLayer : IRenderLayer
{
    private const float AmbulanceScale = 3.0f;
    private const float PatientScale = 2.2f;

    
    private const float FramesPerSecond = 6f;

    private const float SirenSpeed = 6f;
    private const float SirenSize = 2.2f;

    
    private const float TreeSpacing = 0.4f;
    private const float TreeClearance = 0.2f;

    
    private const float PulseScale = 4.5f;
    private const float PulseSlowest = 0.5f;
    private const float PulseFastest = 2.5f;

    private readonly record struct Tree(Vector2 Position, float Size);

    private GameWorld _world = null!;       // postavlja se u Initialize
    private Shader _spriteShader = null!;
    private Shader _sirenShader = null!;
    private Shader _pulseShader = null!;
    private readonly Dictionary<int, float> _pulsePhases = new Dictionary<int, float>();
    private readonly List<Texture2D> _patients = new List<Texture2D>();
    private int _patientColumns;
    private int _patientRows;
    private Texture2D _ambulance = null!;
    private Texture2D _tree = null!;
    private readonly List<Tree> _trees = new List<Tree>();
    private SpriteQuad _quad = null!;

    public void Initialize(GameWorld world)
    {
        _world = world;

        _spriteShader = new Shader(SpriteShaders.Vertex, SpriteShaders.SpriteFragment);
        _sirenShader = new Shader(SpriteShaders.Vertex, SpriteShaders.SirenFragment);
        _pulseShader = new Shader(SpriteShaders.Vertex, SpriteShaders.PulseFragment);

        PatientSet patients = SpriteAssets.LoadPatients();
        _patients.AddRange(patients.Textures);
        _patientColumns = patients.Columns;
        _patientRows = patients.Rows;
        _tree = SpriteAssets.LoadTree();
        _ambulance = SpriteAssets.LoadAmbulance();

        _quad = new SpriteQuad();
        CreateTrees();
    }

    public void Update(GameWorld world)
    {
    }

    public void Render(Camera2D camera)
    {
        float time = RealTime.Seconds;
        WorldMetrics metrics = _world.Config.Metrics;

        AdvancePulses(RealTime.Delta);

        GL.Enable(EnableCap.Blend);
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        _spriteShader.Use();
        _spriteShader.SetMatrix("uViewProj", camera.ViewProjection);
        _spriteShader.SetInt("uTexture", 0);

        DrawTrees();
        DrawPulses(camera, metrics);
        DrawPatients(metrics, time);
        DrawAmbulances(metrics);
        DrawSirenLights(camera, metrics, time);

        GL.Disable(EnableCap.Blend);
    }

    public void Dispose()
    {
        _quad.Dispose();
        foreach (Texture2D patient in _patients)
        {
            patient.Dispose();
        }
        _ambulance.Dispose();
        _tree.Dispose();
    }

    private bool IsPickedUp(EmergencyCall call, WorldMetrics metrics)
    {
        if (call.Patient.IsBeingTreated)
        {
            return true;
        }

        Ambulance? ambulance = call.AssignedAmbulance;
        if (ambulance == null)
        {
            return false;
        }

        float coverDistance = metrics.AmbulanceRadius * AmbulanceScale * 0.5f;
        return Vector2.Distance(ambulance.Position, call.Location.Position) < coverDistance;
    }

    private void AdvancePulses(float deltaSeconds)
    {
        if (_world.IsPaused)
        {
            return;
        }

        foreach (EmergencyCall call in _world.Calls)
        {
            if (call.Patient.IsBeingTreated)
            {
                continue;
            }

            float speed = PulseSlowest + (PulseFastest - PulseSlowest) * (1f - call.Patient.Health);
            _pulsePhases.TryGetValue(call.Id, out float phase);
            _pulsePhases[call.Id] = (phase + deltaSeconds * _world.SpeedMultiplier * speed) % 1f;
        }
    }

    // zut prsten zdrav, crven znaci kritican
    private void DrawPulses(Camera2D camera, WorldMetrics metrics)
    {
        _pulseShader.Use();
        _pulseShader.SetMatrix("uViewProj", camera.ViewProjection);

        foreach (EmergencyCall call in _world.Calls)
        {
            if (IsPickedUp(call, metrics) || !_pulsePhases.TryGetValue(call.Id, out float phase))
            {
                continue;
            }

            Vector3 color = Vector3.Lerp(new Vector3(1f, 0.2f, 0.2f), new Vector3(1f, 0.85f, 0.2f), call.Patient.Health);
            float size = metrics.CallRadius(call.Priority) * PulseScale;

            _pulseShader.SetVector3("uColor", color);
            _pulseShader.SetFloat("uPhase", phase);
            _quad.Draw(_pulseShader, call.Location.Position, size, 1f, 0f, 0, 0, 1, 1);
        }

        _spriteShader.Use();
    }

    // stabla se stavljaju na WorldMargin
    private void CreateTrees()
    {
        GameConfig config = _world.Config;
        float unit = config.Metrics.Unit;
        float margin = config.WorldMargin;
        float clearance = TreeClearance * unit;
        float cell = TreeSpacing * unit;
        var random = new Random(config.Seed + 11);   // isti seed = isto drveće

        for (float y = -margin; y < config.WorldHeight + margin; y += cell)
        {
            for (float x = -margin; x < config.WorldWidth + margin; x += cell)
            {
                float px = x + (float)random.NextDouble() * cell * 0.8f;
                float py = y + (float)random.NextDouble() * cell * 0.8f;
                float size = unit * (0.4f + 0.2f * (float)random.NextDouble());

                bool insideCity = px > -clearance && px < config.WorldWidth + clearance
                               && py > -clearance && py < config.WorldHeight + clearance;
                bool insideBounds = px > -margin + size / 2f && px < config.WorldWidth + margin - size / 2f
                                 && py > -margin + size / 2f && py < config.WorldHeight + margin - size / 2f;

                if (!insideCity && insideBounds)
                {
                    _trees.Add(new Tree(new Vector2(px, py), size));
                }
            }
        }

        // crtanje ide po y osi
        _trees.Sort((a, b) => a.Position.Y.CompareTo(b.Position.Y));
    }

    private void DrawTrees()
    {
        _tree.Bind(TextureUnit.Texture0);
        float aspect = SpriteQuad.AspectOf(_tree, 1, 1);

        foreach (Tree tree in _trees)
        {
            _quad.Draw(_spriteShader, tree.Position, tree.Size, aspect, 0f, 0, 0, 1, 1);
        }
    }

    
    private void DrawPatients(WorldMetrics metrics, float time)
    {
        foreach (EmergencyCall call in _world.Calls)
        {
            if (IsPickedUp(call, metrics))
            {
                continue;
            }

            Texture2D atlas = _patients[call.Id % _patients.Count];
            atlas.Bind(TextureUnit.Texture0);

            int row = Math.Min(call.Patient.Health > 0.5f ? 0 : 1, _patientRows - 1);

            int column = (int)(time * FramesPerSecond + call.Id) % _patientColumns;

            float size = metrics.CallRadius(call.Priority) * PatientScale;
            float aspect = SpriteQuad.AspectOf(atlas, _patientColumns, _patientRows);

            Vector2 position = call.Location.Position;
            float angle = 0f;

            
            if (_patientColumns == 1)
            {
                bool critical = call.Patient.Health <= 0.5f;
                float speed = critical ? 14f : 4f;
                float tilt = critical ? 0.12f : 0.05f;        
                float phase = time * speed + call.Id;

                angle = MathF.Sin(phase) * tilt;
                position.Y -= MathF.Abs(MathF.Sin(phase)) * size * 0.06f;  
            }

            _quad.Draw(_spriteShader, position, size, aspect, angle, column, row, _patientColumns, _patientRows);
        }
    }

    
    private void DrawAmbulances(WorldMetrics metrics)
    {
        _ambulance.Bind(TextureUnit.Texture0);

        foreach (Ambulance ambulance in _world.Ambulances)
        {
            float size = metrics.AmbulanceRadius * AmbulanceScale;
            _quad.Draw(_spriteShader, Lanes.PositionOf(ambulance, _world), size, SpriteQuad.AspectOf(_ambulance, 1, 1), ambulance.Heading, 0, 0, 1, 1);
        }
    }

    
    private void DrawSirenLights(Camera2D camera, WorldMetrics metrics, float time)
    {
        _sirenShader.Use();
        _sirenShader.SetMatrix("uViewProj", camera.ViewProjection);
        _sirenShader.SetFloat("uTime", time);
        _sirenShader.SetFloat("uSpeed", SirenSpeed);

        foreach (Ambulance ambulance in _world.Ambulances)
        {
            
            if (ambulance.IsAvailable)
            {
                continue;
            }

            float size = metrics.AmbulanceRadius * AmbulanceScale * SirenSize;
            _quad.Draw(_sirenShader, Lanes.PositionOf(ambulance, _world), size, 1f, 0f, 0, 0, 1, 1);
        }
    }
}