using System.Globalization;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using static Unity.Burst.Intrinsics.X86.Avx;

public class GatePuzzle : MonoBehaviour
{
    [Header("UI")]
    public GameObject RéponsePanel;
    public TMP_InputField InputField (TMP);

    [Header("Puzzle")]
    public string[] validAnswers =
    {
        "bout du labyrinthe",
        "au bout du labyrinthe",
        "le bout du labyrinthe"
    };
    public UnityEvent onCorrectAnswer;           // hook your gate animation here

    [Header("Death")]
    public string deathSceneName = "Game_over"; 

    bool solved;
    bool dying;

    void Start()
    {
        answerPanel.SetActive(false);
    }

    void Update()
    {
        if (!answerPanel.activeSelf || dying) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            Submit();
        else if (Input.GetKeyDown(KeyCode.Escape))
            HidePanel();
    }

    // Call from your CES: Invoke Events (on enter)
    public void ShowPanel()
    {
        if (solved || dying || answerPanel.activeSelf) return;

        answerPanel.SetActive(true);
        answerInput.text = "";
        answerInput.ActivateInputField();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    // Call from your CES: Invoke Events (on exit), if you have one
    public void HidePanel()
    {
        if (dying || !answerPanel.activeSelf) return;

        answerPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    void Submit()
    {
        string typed = Normalize(answerInput.text);
        if (string.IsNullOrEmpty(typed)) return;   // ignore an empty Enter

        if (validAnswers.Any(a => Normalize(a) == typed))
        {
            solved = true;
            HidePanel();
            onCorrectAnswer.Invoke();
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

    // Lowercase, trim, strip accents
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
