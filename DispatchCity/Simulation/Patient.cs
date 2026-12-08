namespace DispatchCity.Simulation;

public class Patient
{
    private readonly float _survivalSeconds;

    // 1 = zdrav, 0 = izgubljen
    public float Health { get; private set; } = 1f;

    // vozilo tu - zdravlje ne opada
    public bool IsBeingTreated { get; private set; }

    public bool IsDead
    {
        get { return Health <= 0f; }
    }

    // broj sekundi za health 1->0
    public Patient(float survivalSeconds)
    {
        _survivalSeconds = survivalSeconds;
    }

    public void BeginTreatment()
    {
        IsBeingTreated = true;
    }

    public void Update(float deltaSeconds)
    {
        if (IsBeingTreated)
        {
            return;
        }
        Health = Math.Max(0f, Health - deltaSeconds / _survivalSeconds);
    }
}