using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

namespace DispatchCity.Rendering;

public class Texture2D : IDisposable
{
    public int Handle { get; }
    public int Width { get; }
    public int Height { get; }

    private Texture2D(int width, int height, byte[] rgba)
    {
        Width = width;
        Height = height;
        Handle = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, Handle);
        GL.PixelStore(PixelStoreParameter.UnpackAlignment, 1);
        GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgba8, width, height, 0,
            PixelFormat.Rgba, PixelType.UnsignedByte, rgba);

        // Mipmape
        GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

        // linearno skaliranje
        // clamp to edge: ivice se ponavljaju, a ne uvijaju 
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.LinearMipmapLinear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);
    }

    // tekstura iz niza piskela (RGBA, 4 bajta po pikselu)
    public static Texture2D FromPixels(int width, int height, byte[] rgba)
    {
        return new Texture2D(width, height, rgba);
    }

    // tekstura iz png fajla
    public static Texture2D? FromFile(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        using (Stream stream = File.OpenRead(path))
        {
            ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
            return new Texture2D(image.Width, image.Height, image.Data);
        }
    }

    public void Bind(TextureUnit unit)
    {
        GL.ActiveTexture(unit);
        GL.BindTexture(TextureTarget.Texture2D, Handle);
    }

    public void Dispose()
    {
        GL.DeleteTexture(Handle);
    }
}