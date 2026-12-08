using DispatchCity.Config;
using DispatchCity.Simulation;

namespace DispatchCity.Rendering;

// pozivi na mapi
public class CallLayer : InstancedCircleLayer
{
    private const float FullFill = 0.8f;
    private const float EmptyFill = 0.3f;

    public CallLayer(Shader shader) : base(shader)
    {
    }

    protected override bool IsDynamic
    {
        get { return true; }
    }

    protected override void Collect(GameWorld world, List<CircleInstance> into)
    {
        WorldMetrics metrics = world.Config.Metrics;

        foreach (EmergencyCall call in world.Calls)
        {
            if (call.Status == CallStatus.Attended)
            {
                continue;
            }
            float ringRadius = metrics.CallRadius(call.Priority);
            float health = call.Patient.Health;
            float fillRadius = ringRadius * (EmptyFill + (FullFill - EmptyFill) * health);

            into.Add(new CircleInstance(call.Location.Position, ringRadius, Palette.CallRing(call.Severity)));
            into.Add(new CircleInstance(call.Location.Position, fillRadius, Palette.HealthColor(health)));
        }
    }
}