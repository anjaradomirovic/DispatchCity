using System.Numerics;

namespace DispatchCity.Rendering;

public class Camera2D
{
    private const float MaxZoom = 8f;

    private readonly Vector2 _boundsMin;
    private readonly Vector2 _boundsMax;
    private float _viewportWidth;
    private float _viewportHeight;

    public Vector2 Center { get; private set; }
    public float Zoom { get; private set; } = 1f;

    public Camera2D(Vector2 boundsMin, Vector2 boundsMax, float viewportWidth, float viewportHeight)
    {
        _boundsMin = boundsMin;
        _boundsMax = boundsMax;
        _viewportWidth = viewportWidth;
        _viewportHeight = viewportHeight;
        Center = (boundsMin + boundsMax) / 2f;
    }

    private float Aspect
    {
        get { return _viewportWidth / _viewportHeight; }
    }

   
    private float FitHeight
    {
        get
        {
            float boundsWidth = _boundsMax.X - _boundsMin.X;
            float boundsHeight = _boundsMax.Y - _boundsMin.Y;
            return Math.Max(boundsHeight, boundsWidth / Aspect);
        }
    }

    private float ViewHeight
    {
        get { return FitHeight / Zoom; }
    }

    private float ViewWidth
    {
        get { return ViewHeight * Aspect; }
    }

    public Matrix4x4 ViewProjection
    {
        get
        {
            float halfWidth = ViewWidth / 2f;
            float halfHeight = ViewHeight / 2f;
            return Matrix4x4.CreateOrthographicOffCenter(
                Center.X - halfWidth, Center.X + halfWidth,
                Center.Y + halfHeight, Center.Y - halfHeight,
                0f, 1f);
        }
    }

    public void SetViewport(float width, float height)
    {
        if (width > 0f && height > 0f)
        {
            _viewportWidth = width;
            _viewportHeight = height;
            ClampCenter();
        }
    }

 
    public Vector2 ScreenToWorld(Vector2 screen)
    {
        float nx = screen.X / _viewportWidth - 0.5f;
        float ny = screen.Y / _viewportHeight - 0.5f;
        return Center + new Vector2(nx * ViewWidth, ny * ViewHeight);
    }

    
    public void Pan(Vector2 screenDelta)
    {
        float worldPerPixel = ViewHeight / _viewportHeight;
        Center -= screenDelta * worldPerPixel;
        ClampCenter();
    }

    
    public void ZoomAt(Vector2 screenPoint, float factor)
    {
        Vector2 before = ScreenToWorld(screenPoint);
        Zoom = Math.Clamp(Zoom * factor, 1f, MaxZoom);
        Vector2 after = ScreenToWorld(screenPoint);
        Center += before - after;
        ClampCenter();
    }

    // ne izlazi van granica, centrira se na sredinu ako je veci viewport od granica
    private void ClampCenter()
    {
        Center = new Vector2(
            ClampAxis(Center.X, ViewWidth, _boundsMin.X, _boundsMax.X),
            ClampAxis(Center.Y, ViewHeight, _boundsMin.Y, _boundsMax.Y));
    }

    private static float ClampAxis(float center, float viewSize, float min, float max)
    {
        if (viewSize >= max - min)
        {
            return (min + max) / 2f;
        }

        float half = viewSize / 2f;
        return Math.Clamp(center, min + half, max - half);
    }
}