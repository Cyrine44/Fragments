using UnityEngine;

// Hides the skybox behind a dark panel (solid color) and brings the skybox back on demand.
public class CameraBackground : MonoBehaviour
{
    public Camera targetCamera;                   // leave empty to use the Main Camera
    public Color solidColor = Color.black;
    public bool startAsSolidColor = true;         // turns the background black as soon as the scene loads

    void Awake()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        if (startAsSolidColor) UseSolidColor();
    }

    public void UseSolidColor()
    {
        if (targetCamera == null) return;
        targetCamera.clearFlags = CameraClearFlags.SolidColor;
        targetCamera.backgroundColor = solidColor;
    }

    // Hook to FadeToWhite's "On Full White ()"
    public void UseSkybox()
    {
        if (targetCamera == null) return;
        targetCamera.clearFlags = CameraClearFlags.Skybox;
    }
}
