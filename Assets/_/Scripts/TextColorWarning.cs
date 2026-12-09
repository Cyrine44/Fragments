using UnityEngine;
using TMPro;

// Turns a TMP text red (or any color) from a UnityEvent, since events can't set a Color directly.
public class TextColorWarning : MonoBehaviour
{
    public TMP_Text target;                       // drag: Chrono_Text
    public Color warningColor = Color.red;

    Color originalColor;

    void Awake()
    {
        if (target != null) originalColor = target.color;
    }

    // Hook to the timer's "On Warning ()"
    public void Apply()
    {
        if (target != null) target.color = warningColor;
    }

    // Hook to the timer's "On Started ()" so a restart goes back to normal
    public void ResetColor()
    {
        if (target != null) target.color = originalColor;
    }
}
