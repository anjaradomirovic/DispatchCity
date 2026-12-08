using System.Diagnostics;

namespace DispatchCity.Rendering;

public static class RealTime
{
	private const float MaxDeltaSeconds = 0.1f;

	private static readonly Stopwatch Clock = Stopwatch.StartNew();
	private static float _lastFrameSeconds;

	public static float Seconds
	{
		get { return (float)Clock.Elapsed.TotalSeconds; }
	}
	//dt
	public static float Delta { get; private set; }

	// pre svakog frejma
	public static void BeginFrame()
	{
		float now = Seconds;
		Delta = MathF.Min(now - _lastFrameSeconds, MaxDeltaSeconds);
		_lastFrameSeconds = now;
	}
}