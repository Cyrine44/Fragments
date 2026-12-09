using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GatePuzzle : MonoBehaviour
{
    [Header("UI")]
    public GameObject reponsePanel;
    public TMP_InputField inputField;

    [Header("Puzzle")]
    public string[] validAnswers =
    {
        "bout du labyrinthe",
        "au bout du labyrinthe",
        "le bout du labyrinthe"
    };

    [Header("On correct answer")]
    
    public GameObject triggerCubeSuccess;

    [Header("Death")]
    public string deathSceneName = "Game_over";

    bool solved;
    bool dying;

    void Start()
    {
        reponsePanel.SetActive(false);
        if (triggerCubeSuccess != null) triggerCubeSuccess.SetActive(false);
    }

    void Update()
    {
        if (!reponsePanel.activeSelf || dying) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            Submit();
        else if (Input.GetKeyDown(KeyCode.Escape))
            HidePanel();
    }

    
    public void ShowPanel()
    {
        if (solved || dying || reponsePanel.activeSelf) return;

        reponsePanel.SetActive(true);
        inputField.text = "";
        inputField.ActivateInputField();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

   
    public void HidePanel()
    {
        if (dying || !reponsePanel.activeSelf) return;

        reponsePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    void Submit()
    {
        string typed = Normalize(inputField.text);
        if (string.IsNullOrEmpty(typed)) return;

        if (validAnswers.Any(a => Normalize(a) == typed))
        {
            solved = true;
            HidePanel();                                
            if (triggerCubeSuccess != null) triggerCubeSuccess.SetActive(true);
        }
        else
        {
            Die();
        }
    }

    void Die()
    {
        dying = true;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(deathSceneName);
    }

    
    string Normalize(string s)
    {
        string decomposed = s.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
