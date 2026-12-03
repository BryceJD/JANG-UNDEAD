using UnityEngine;

// Goes on a scene's camera. Keeps the picture at 16:9 on any screen shape by drawing
// into a 16:9 part of the screen and leaving black bars around it, so nothing at the
// edges of the level is ever cut off. Canvases set to "Screen Space - Camera" with this
// camera stay inside the same area.
[RequireComponent(typeof(Camera))]
public class AspectLock : MonoBehaviour
{
    public const float TargetAspect = 16f / 9f;

    private Camera lockedCamera;
    private int lastScreenWidth;
    private int lastScreenHeight;

    private void Awake()
    {
        lockedCamera = GetComponent<Camera>();
        CreateBars();
        Apply();
    }

    // Update is called once per frame
    void Update()
    {
        //The screen changes shape when the player goes fullscreen or resizes the window
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            Apply();
        }
    }

    private void Apply()
    {
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
        lockedCamera.rect = ViewportFor(lastScreenWidth, lastScreenHeight);
    }

    // The part of the screen to draw in, as fractions of the screen (0 to 1).
    // It has no Unity scene in it, so it can be checked outside the editor.
    public static Rect ViewportFor(float screenWidth, float screenHeight)
    {
        if (screenWidth <= 0f || screenHeight <= 0f) return new Rect(0f, 0f, 1f, 1f);

        float screenAspect = screenWidth / screenHeight;

        if (screenAspect > TargetAspect)
        {
            //Screen is wider than 16:9: bars at the left and right
            float width = TargetAspect / screenAspect;
            return new Rect((1f - width) / 2f, 0f, width, 1f);
        }

        //Screen is taller than 16:9: bars at the top and bottom
        float height = screenAspect / TargetAspect;
        return new Rect(0f, (1f - height) / 2f, 1f, height);
    }

    // A camera only clears the part of the screen it draws in, so a second camera
    // that draws nothing fills the whole screen with black first.
    private void CreateBars()
    {
        GameObject bars = new GameObject("BlackBars");
        bars.transform.SetParent(transform, false);

        Camera barsCamera = bars.AddComponent<Camera>();
        barsCamera.depth = lockedCamera.depth - 1f;
        barsCamera.clearFlags = CameraClearFlags.SolidColor;
        barsCamera.backgroundColor = Color.black;
        barsCamera.cullingMask = 0;
        barsCamera.orthographic = true;
    }
}
