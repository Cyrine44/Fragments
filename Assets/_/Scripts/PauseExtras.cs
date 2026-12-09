using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Works next to your teacher's PauseMenu.cs. Hook Freeze() to "On Pause ()" and Unfreeze() to "On Resume ()".
public class PauseExtras : MonoBehaviour
{
    // Type the exact script names to turn off while paused (e.g. the camera look script).
    // They are searched on the object tagged "Player" and on the Main Camera (and their children).
    public string[] scriptNamesToDisable;

    readonly List<MonoBehaviour> disabledScripts = new List<MonoBehaviour>();

    public void Freeze()
    {
        AudioListener.pause = true;              // pauses music and sounds

        if (scriptNamesToDisable == null || scriptNamesToDisable.Length == 0) return;

        var roots = new List<GameObject>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) roots.Add(player);
        if (Camera.main != null) roots.Add(Camera.main.gameObject);

        foreach (GameObject root in roots)
        {
            foreach (MonoBehaviour mb in root.GetComponentsInChildren<MonoBehaviour>())
            {
                if (mb != null && mb.enabled && scriptNamesToDisable.Contains(mb.GetType().Name))
                {
                    mb.enabled = false;
                    disabledScripts.Add(mb);
                }
            }
        }
    }

    public void Unfreeze()
    {
        AudioListener.pause = false;

        foreach (MonoBehaviour mb in disabledScripts)
            if (mb != null) mb.enabled = true;
        disabledScripts.Clear();
    }

    void OnDestroy()
    {
        AudioListener.pause = false;             // next scene must not start silent
    }
}
