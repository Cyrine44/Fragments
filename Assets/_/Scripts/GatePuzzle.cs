using System.Collections;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class GatePuzzle : MonoBehaviour
{
    [Header("UI")]
    public GameObject answerPanel;
    public TMP_InputField answerInput;
    public TMP_Text feedbackText;

    [Header("Puzzle")]
    public string[] validAnswers =
    {
        "bout du labyrinthe",
        "au bout du labyrinthe",
        "le bout du labyrinthe"
    };
    public UnityEvent onCorrectAnswer;           // hook your gate animation here

    [Header("Death")]
    public string deathSceneName = "GameOver";   // must be added in File > Build Settings
    public float deathDelay = 1.5f;
    public string wrongAnswerMessage = "Mauvaise réponse...";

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

    // Call from your collider event: On Trigger Enter
    public void ShowPanel()
    {
        if (solved || dying || answerPanel.activeSelf) return;

        answerPanel.SetActive(true);
        feedbackText.text = "";
        answerInput.text = "";
        answerInput.ActivateInputField();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    // Call from your collider event: On Trigger Exit
    public void HidePanel()
    {
        if (dying || !answerPanel.activeSelf) return;

        answerPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    // Also hook this to the Submit button's OnClick
    public void Submit()
    {
        if (solved || dying) return;

        string typed = Normalize(answerInput.text);
        if (string.IsNullOrEmpty(typed)) return;

        if (validAnswers.Any(a => Normalize(a) == typed))
        {
            solved = true;
            HidePanel();
            onCorrectAnswer.Invoke();
        }
        else
        {
            StartCoroutine(DieRoutine());
        }
    }

    IEnumerator DieRoutine()
    {
        dying = true;
        feedbackText.text = wrongAnswerMessage;
        answerInput.interactable = false;

        yield return new WaitForSecondsRealtime(deathDelay);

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
