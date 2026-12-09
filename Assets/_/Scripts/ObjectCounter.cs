using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class ObjectCounter : MonoBehaviour
{
    public int required = 3;                       // how many good objects to collect

    [Header("Display (optional)")]
    public TMP_Text text;                          // e.g. a TMP text on the Canvas
    public string format = "Objets : {0}/{1}";     // {0} = collected, {1} = required

    [Header("Events")]
    public UnityEvent onAllCollected;              // fires once, when the last one is picked up

    int count;

    void Start()
    {
        Display();
    }

    // Call from the CES (Invoke Events) when a GOOD object is picked up
    public void AddOne()
    {
        if (count >= required) return;

        count++;
        Display();

        if (count >= required)
            onAllCollected.Invoke();
    }

    void Display()
    {
        if (text != null)
            text.text = string.Format(format, count, required);
    }
}
