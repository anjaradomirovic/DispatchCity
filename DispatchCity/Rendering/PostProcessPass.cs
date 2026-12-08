using System.Numerics;
using OpenTK.Graphics.OpenGL4;

namespace DispatchCity.Rendering;

// sivo pri pauzi, crvena vinejta i sjaj pri spasenju 
public class PostProcessPass : IDisposable
{
    private readonly SceneBuffer _scene;
    private readonly Shader _shader;
    private readonly QuadMesh _quad;

    public PostProcessPass(int width, int height)
    {
        _scene = new SceneBuffer(width, height);
        _shader = new Shader(EffectShaders.PostVertex, EffectShaders.PostFragment);

        _quad = QuadMesh.FullScreen();
    }

    public void Resize(int width, int height)
    {
        _scene.Resize(width, height);
    }

    public void Begin()
    {
        _scene.Bind();
        GL.Clear(ClearBufferMask.ColorBufferBit);
    }

    public void End(Camera2D camera, PostEffects effects)
    {
        _scene.Unbind();
        GL.Viewport(0, 0, _scene.Width, _scene.Height);
        GL.Disable(EnableCap.Blend);

        _shader.Use();
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, _scene.Texture);
        _shader.SetInt("uScene", 0);
        _shader.SetFloat("uAspect", _scene.Width / (float)_scene.Height);
        _shader.SetFloat("uGray", effects.Gray);
        _shader.SetFloat("uVignette", effects.Vignette);
        _shader.SetVector3("uVignetteColor", Palette.VignetteRed);
        _shader.SetFloat("uGlow", effects.Glow);
        _shader.SetFloat("uGlowProgress", effects.GlowProgress);
        _shader.SetVector3("uGlowColor", Palette.GlowRed);

        Matrix4x4 viewProjection = camera.ViewProjection;
        Vector4 center = Vector4.Transform(new Vector4(effects.GlowPosition, 0f, 1f), viewProjection);
        Vector4 edge = Vector4.Transform(
            new Vector4(effects.GlowPosition + new Vector2(effects.GlowRadius, 0f), 0f, 1f), viewProjection);
        _shader.SetVector2("uGlowCenter", center.X * 0.5f + 0.5f, center.Y * 0.5f + 0.5f);
        _shader.SetFloat("uGlowRadius", MathF.Abs(edge.X - center.X) * 0.5f);

        _quad.Draw();
    }

    public void Dispose()
    {
        _scene.Dispose();
        _quad.Dispose();
        GL.DeleteProgram(_shader.Handle);
    }
}