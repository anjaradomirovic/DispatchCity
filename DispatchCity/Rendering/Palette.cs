using System.Numerics;
using DispatchCity.Core;
using DispatchCity.Simulation;

namespace DispatchCity.Rendering;

// Sve boje za celu igru
public static class Palette
{
    public static Vector3 Background
    {
        get { return FromHex(0xF6F3EA); }
    }

    public static Vector3 RoadColor(RoadType type)
    {
        switch (type)
        {
            case RoadType.Avenue:
                return FromHex(0xF6CF8E);   // topla svetlonarandžasta
            case RoadType.Main:
                return FromHex(0xF1E2B8);   // svetložuta
            default:
                return FromHex(0xDDD8CB);   // svetlosiva
        }
    }

    // Strelica na jednosmernoj ulici
    public static Vector3 OneWayArrow
    {
        get { return FromHex(0xA8A18E); }
    }

    public static Vector3 HospitalRing
    {
        get { return FromHex(0xF08A7E); }   // koral
    }

    // guzva: bledozuta ka narandzastoj
    public static Vector3 JamMid
    {
        get { return FromHex(0xF6D77A); }
    }

    public static Vector3 JamHigh
    {
        get { return FromHex(0xF08A3C); }
    }

    // toplotna mapa
    public static Vector3 HeatNear
    {
        get { return FromHex(0xF6EBB5); }
    }

    public static Vector3 HeatMid
    {
        get { return FromHex(0xF4B66E); }
    }

    public static Vector3 HeatFar
    {
        get { return FromHex(0xD9695F); }
    }

    // ispuna-poziv
    public static Vector3 HealthColor(float health)
    {
        Vector3 critical = FromHex(0xF08A3C);
        Vector3 healthy = FromHex(0xF4E3A1);
        return Vector3.Lerp(critical, healthy, Math.Clamp(health, 0f, 1f));
    }

    // prsten-poziv
    public static Vector3 CallRing(InjurySeverity severity)
    {
        return severity == InjurySeverity.Heavy ? FromHex(0xE5634F) : FromHex(0xB9B29F);
    }

    public static Vector3 Ambulance
    {
        get { return FromHex(0xE5634F); }   // tamniji koral
    }

    public static Vector3 HospitalFill
    {
        get { return FromHex(0xFFFFFF); }
    }

    
    public static Vector3 ClosedRoad
    {
        get { return FromHex(0x9E3B33); }
    }

    // Uvodni ekran
    public static Vector3 MenuSkyTop { get { return FromHex(0x6FB1E6); } }
    public static Vector3 MenuSkyBottom { get { return FromHex(0xD6EEFA); } }
    public static Vector3 MenuGrassFar { get { return FromHex(0x9ED36B); } }
    public static Vector3 MenuGrassNear { get { return FromHex(0x5FA844); } }
    public static Vector3 MenuCloud { get { return FromHex(0xFFFFFF); } }
    public static Vector3 MenuTrack { get { return FromHex(0x8A5A3C); } }
    public static Vector3 MenuTrackEdge { get { return FromHex(0x4A2E1C); } }
    public static Vector3 MenuPlate { get { return FromHex(0x6D1A2E); } }

    
    public static Vector3 RoadBorder
    {
        get { return FromHex(0x3B3733); }
    }

    public static Vector3 Grass
    {
        get { return FromHex(0xDCE8C4); }
    }

    public static Vector3 Forest
    {
        get { return FromHex(0xC3D9A8); }
    }

    public static Vector3 Water
    {
        get { return FromHex(0xB5D6E3); }
    }

    public static Vector3 Shore
    {
        get { return FromHex(0xEFE6C8); }
    }

    public static Vector3 VignetteRed
    {
        get { return FromHex(0xC8402F); }
    }

    public static Vector3 GlowRed
    {
        get { return FromHex(0xE5262B); }
    }

    private static Vector3 FromHex(int rgb)
    {
        float r = ((rgb >> 16) & 0xFF) / 255f;
        float g = ((rgb >> 8) & 0xFF) / 255f;
        float b = (rgb & 0xFF) / 255f;
        return new Vector3(r, g, b);
    }
}