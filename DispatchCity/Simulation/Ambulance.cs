using DispatchCity.Config;
using DispatchCity.Core;
using DispatchCity.Pathfinding;
using DispatchCity.Simulation.State;
using DispatchCity.Simulation.States;
using System.Numerics;

namespace DispatchCity.Simulation;

// vozilo zna - na kojoj je ulici, predjeni put na njoj
// ono sto radi -> stanje (Idle, EnRoute, Attending, Returning)
public class Ambulance
{
    private const float SimulationSpeed = 4f;

    private readonly IPathfinder _pathfinder;
    private readonly List<Edge> _path = new List<Edge>();
    private int _pathIndex;
    private float _distanceOnEdge;
    private float _tripTotalSeconds;
    private Node? _target;

    public Hospital Hospital { get; }
    public GameConfig Config { get; }

    // cvor pocetka ulice ili onaj na koji je stigao
    public Node CurrentNode { get; private set; }

    public IAmbulanceState State { get; private set; }

    // null kad je slobodno
    public EmergencyCall? Call { get; private set; }

    public event Action<EmergencyCall>? CallCompleted;

    public bool IsAvailable
    {
        get { return State is IdleState; }
    }

    public bool HasArrived
    {
        get { return _pathIndex >= _path.Count; }
    }

    public float RemainingSeconds
    {
        get
        {
            float total = 0f;
            for (int i = _pathIndex; i < _path.Count; i++)
            {
                Edge edge = _path[i];
                float seconds = edge.TravelTime / SimulationSpeed;
                if (i == _pathIndex)
                {
                    seconds *= 1f - _distanceOnEdge / edge.Length;
                }
                total += seconds;
            }
            return total;
        }
    }

    // od 0 do 1, kad stigne 1
    public float TripProgress
    {
        get
        {
            if (HasArrived || _tripTotalSeconds <= 0f || float.IsInfinity(_tripTotalSeconds))
            {
                return 1f;
            }
            return Math.Clamp(1f - RemainingSeconds / _tripTotalSeconds, 0f, 1f);
        }
    }

    public Edge? CurrentEdge
    {
        get { return HasArrived ? null : _path[_pathIndex]; }
    }

    
    public Vector2 Position
    {
        get
        {
            if (HasArrived)
            {
                return CurrentNode.Position;
            }

            Edge edge = _path[_pathIndex];
            float t = _distanceOnEdge / edge.Length;
            // lerp - linearna interpolacija 
            return Vector2.Lerp(edge.From.Position, edge.To.Position, t);
            
        }
    }

    public Ambulance(Node start, Hospital hospital, IPathfinder pathfinder, GameConfig config)
    {
        CurrentNode = start;
        Hospital = hospital;
        Config = config;
        _pathfinder = pathfinder;
        State = new IdleState();
    }
    private float _lastHeading;

    // ugao pravca po radijanima, atan2
    public float Heading
    {
        get
        {
            if (!HasArrived)
            {
                Edge edge = _path[_pathIndex];
                Vector2 direction = edge.To.Position - edge.From.Position;
                _lastHeading = MathF.Atan2(direction.Y, direction.X);
            }
            return _lastHeading;
        }
    }
    public void ChangeState(IAmbulanceState state)
    {
        State = state;
        state.Enter(this);
    }

    // krece ka pozivu
    public void Assign(EmergencyCall call)
    {
        Call = call;
        call.AssignTo(this);
        ChangeState(new EnRouteState());
    }

    // mrtav -> brise poziv
    public void Abort()
    {
        Call = null;
        ChangeState(new ReturningState());
    }

    public void CompleteCall()
    {
        EmergencyCall? finished = Call;
        Call = null;
        if (finished != null)
        {
            CallCompleted?.Invoke(finished);
        }
    }

   
    public bool DriveTo(Node target)
    {
        IReadOnlyList<Edge>? path = _pathfinder.FindPath(CurrentNode, target);
        if (path == null)
        {
            return false;
        }

        _target = target;
        _path.Clear();
        _path.AddRange(path);
        _pathIndex = 0;
        _distanceOnEdge = 0f;
        _tripTotalSeconds = RemainingSeconds;
        return true;
    }

    private bool IsPathBlocked()
    {
        for (int i = _pathIndex; i < _path.Count; i++)
        {
            if (_path[i].IsClosed)
            {
                return true;
            }
        }
        return false;
    }

    private bool Replan()
    {
        if (_target == null)
        {
            return false;
        }
        return DriveTo(_target);
    }

    public void Update(float deltaSeconds)
    {
        Move(deltaSeconds);
        State.Update(this, deltaSeconds);
    }

    private void Move(float deltaSeconds)
    {
        float timeLeft = deltaSeconds * SimulationSpeed;

        while (!HasArrived && timeLeft > 0f)
        {
            if (_distanceOnEdge == 0f && IsPathBlocked())
            {
                if (!Replan())
                {
                    return;   
                }
                continue;
            }

            Edge edge = _path[_pathIndex];
            float travelTime = edge.TravelTime;

            if (float.IsPositiveInfinity(travelTime))
            {
                return;
            }

            float speed = edge.Length / travelTime;
            float timeToEnd = (edge.Length - _distanceOnEdge) / speed;

            if (timeLeft >= timeToEnd)
            {
                timeLeft -= timeToEnd;
                CurrentNode = edge.To;
                _pathIndex++;
                _distanceOnEdge = 0f;
            }
            else
            {
                _distanceOnEdge += speed * timeLeft;
                timeLeft = 0f;
            }
        }
    }
}