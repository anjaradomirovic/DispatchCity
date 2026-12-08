namespace DispatchCity.Config;

// Svi parametri igre na jednom mestu
// Nivo je samo jedan skup ovih vrednosti.
public class GameConfig
{
    public float WorldWidth { get; set; } = 1000f;
    public float WorldHeight { get; set; } = 800f;
    public int Seed { get; set; } = 12345;

    // sirina kontrolnog panela - razmer sirine prozora
    // mapa - 0.74, panel - 0.26 
    public float PanelWidthRatio { get; set; } = 0.26f;

    public WorldMetrics Metrics
    {
        get { return new WorldMetrics(Spacing); } //unit
    }

    // margina oko mape, granica za vodu/drvece
    public float WorldMargin
    {
        get { return Metrics.WorldMargin; }
    }

    // levo true, desno false
    public bool DriveOnLeft { get; set; } = true;

    // manje - gusci grad, vece - razudjeniji
    public float Spacing { get; set; } = 75f;

    public float ExtraEdgeChance { get; set; } = 0.35f;

    // jednosmerne
    public float OneWayFraction { get; set; } = 0.18f;

    // Pozivi
    public float FirstCallDelaySeconds { get; set; } = 2f;
    public float CallIntervalSeconds { get; set; } = 8f;      // razmak izmedju poziva
    public int MaxActiveCalls { get; set; } = 6;

    // guzva
    public bool JamsEnabled { get; set; } = true;
    public float FirstJamDelaySeconds { get; set; } = 10f;
    public float JamIntervalSeconds { get; set; } = 15f;      // razmak izmedju guzvi
    public float JamDurationSeconds { get; set; } = 30f;
    public int MaxActiveJams { get; set; } = 3;
    public float CongestionEaseSeconds { get; set; } = 3f;    // smooth prelaz guzve

    // guzva menja vreme dolaska
    public float HeatMapRefreshSeconds { get; set; } = 1f;

    // igra traje dok se svi ne obrade
    public int CallsPerLevel { get; set; } = 15;

    // poeni za spasenog pacijenta, po prioritetu poziva.
    public int PointsLow { get; set; } = 10;
    public int PointsMedium { get; set; } = 20;
    public int PointsHigh { get; set; } = 40;

    // po prioritetu sa pune pomoci na 0
    public float HighPrioritySurvivalSeconds { get; set; } = 60f;
    public float MediumPrioritySurvivalSeconds { get; set; } = 120f;
    public float LowPrioritySurvivalSeconds { get; set; } = 240f;

    // nizak je 1 - (visok + srednji)
    public float HighPriorityChance { get; set; } = 0.2f;
    public float MediumPriorityChance { get; set; } = 0.3f;
    public float HeavyInjuryChance { get; set; } = 0.4f;

    // Zadržavanje vozila na licu mesta (sekunde igre).
    public float LightSceneSeconds { get; set; } = 4f;
    public float HeavyLoadSeconds { get; set; } = 3f;

    public static GameConfig Level1()
    {
        return new GameConfig();
    }
}