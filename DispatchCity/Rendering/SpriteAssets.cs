namespace DispatchCity.Rendering;


public record PatientSet(List<Texture2D> Textures, int Columns, int Rows);

public static class SpriteAssets
{
    private static string Folder
    {
        get { return Path.Combine(AppContext.BaseDirectory, "assets"); }
    }

    public static PatientSet LoadPatients()
    {
        var textures = new List<Texture2D>();
        for (int i = 1; ; i++)
        {
            Texture2D? texture = Texture2D.FromFile(Path.Combine(Folder, "patient_" + i + ".png"));
            if (texture == null)
            {
                break;
            }
            textures.Add(texture);
        }

        if (textures.Count == 0)
        {
            textures.Add(PlaceholderSprites.CreateGrandmaAtlas());
            return new PatientSet(textures, 4, 2);
        }

        return new PatientSet(textures, 1, 1);
    }

  public static Texture2D LoadAmbulance()
    {
        return Texture2D.FromFile(Path.Combine(Folder, "ambulance.png")) ?? PlaceholderSprites.CreateAmbulance();
    }

    public static Texture2D LoadTree()
    {
        return Texture2D.FromFile(Path.Combine(Folder, "tree.png")) ?? PlaceholderSprites.CreateTree();
    }
}