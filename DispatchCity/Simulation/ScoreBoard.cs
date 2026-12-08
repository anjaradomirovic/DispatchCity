using DispatchCity.Config;

namespace DispatchCity.Simulation;

public class ScoreBoard
{
    private readonly GameConfig _config;
    private float _totalResponseSeconds;

    //spaseni, izgubljeni, poeni
    public int Saved { get; private set; }
    public int Lost { get; private set; }
    public int Points { get; private set; }

    //prosecno vreme od poziva do dolaska
    public float AverageResponseSeconds
    {
        get { return Saved == 0 ? 0f : _totalResponseSeconds / Saved; }
    }

    public ScoreBoard(GameConfig config)
    {
        _config = config;
    }

    public void RecordSaved(EmergencyCall call)
    {
        Saved++;
        _totalResponseSeconds += call.ResponseSeconds;
        Points += PointsFor(call.Priority);
    }

    public void RecordLost()
    {
        Lost++;
    }

    private int PointsFor(Priority priority)
    {
        switch (priority)
        {
            case Priority.High:
                return _config.PointsHigh;
            case Priority.Medium:
                return _config.PointsMedium;
            default:
                return _config.PointsLow;
        }
    }
}